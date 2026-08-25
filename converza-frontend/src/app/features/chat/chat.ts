import { Component, inject, signal, computed, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatIconModule } from '@angular/material/icon';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { Subscription } from 'rxjs';
import { filter } from 'rxjs/operators';

import { ConversationList } from './components/conversation-list';
import { ChatWindow } from './components/chat-window';

import { ChatService } from '../../core/services/chat.service';
import { SignalRService } from '../../core/services/signalr.service';
import { AuthService } from '../../core/services/auth.service';
import {
  ConversationVM,
  MessageViewModel,
  PrivateChat,
  ReadReceiptVM,
  IndicateTyping,
  LoggedUser,
  PaginationFilter,
} from '../../core/models';

export interface Conversation {
  uid: string;
  customerName: string;
  lastMessage: string;
  lastMessageTime: Date;
  unreadCount: number;
  status: 'new' | 'assigned' | 'resolved';
  channel: string;
  avatarUrl?: string;
  customerId: number;
  conversationId: number;
  agentId: number | null;
  groupId: number | null;
  groupName: string;
  pageId: string;
  pageName: string;
  conversationType: string;
}

export interface ChatMessage {
  uid: string;
  conversationUid: string;
  senderName: string;
  senderType: 'agent' | 'customer' | 'system';
  content: string;
  timestamp: Date;
  isRead: boolean;
  attachments?: ChatAttachment[];
  isTyping?: boolean;
  conversationDetailId?: number;
  tempChatId?: string;
}

export interface ChatAttachment {
  uid: string;
  fileName: string;
  fileUrl: string;
  fileType: string;
  fileSize: number;
}

const MESSAGES_PAGE_SIZE = 50;
const CONVERSATIONS_PAGE_SIZE = 20;
const CALLER_APP_TYPE_WEB = 0;

@Component({
  selector: 'app-chat',
  standalone: true,
  imports: [
    CommonModule,
    MatSidenavModule,
    MatIconModule,
    MatSnackBarModule,
    ConversationList,
    ChatWindow,
  ],
  templateUrl: './chat.html',
  styleUrl: './chat.scss',
})
export class Chat implements OnInit, OnDestroy {
  private readonly chatService = inject(ChatService);
  private readonly signalRService = inject(SignalRService);
  private readonly authService = inject(AuthService);
  private readonly snackBar = inject(MatSnackBar);
  private readonly subscriptions = new Subscription();

  private currentUser: LoggedUser | null = null;

  conversations = signal<Conversation[]>([]);
  selectedConversationUid = signal<string | null>(null);
  messages = signal<ChatMessage[]>([]);
  isLoadingConversations = signal(false);
  isLoadingMessages = signal(false);

  selectedConversation = computed(() => {
    const uid = this.selectedConversationUid();
    return this.conversations().find(c => c.uid === uid) ?? null;
  });

  currentMessages = computed(() => {
    const uid = this.selectedConversationUid();
    if (!uid) return [];
    return this.messages().filter(m => m.conversationUid === uid);
  });

  ngOnInit(): void {
    this.currentUser = this.authService.getUser();
    this.loadConversations();
    this.startSignalRConnection();
    this.subscribeToSignalREvents();
  }

  ngOnDestroy(): void {
    this.subscriptions.unsubscribe();
    this.signalRService.stopConnection();
  }

  private startSignalRConnection(): void {
    const token = this.authService.getToken();
    if (!token) return;

    this.signalRService.startConnection(token);

    const connSub = this.signalRService.connectionState$
      .pipe(filter(state => state === 'connected'))
      .subscribe(() => {
        if (this.currentUser) {
          this.signalRService.agentJoined(
            this.currentUser.userId,
            CALLER_APP_TYPE_WEB,
            false
          );
        }
      });

    this.subscriptions.add(connSub);
  }

  private subscribeToSignalREvents(): void {
    this.subscriptions.add(
      this.signalRService.messageReceived$.subscribe(msg => {
        this.handleIncomingMessage(msg);
      })
    );

    this.subscriptions.add(
      this.signalRService.notification$.subscribe(notification => {
        this.handleNotification(notification);
      })
    );

    this.subscriptions.add(
      this.signalRService.typingIndicator$.subscribe(typing => {
        this.handleTypingIndicator(typing);
      })
    );

    this.subscriptions.add(
      this.signalRService.conversationStatus$.subscribe(statusUpdate => {
        this.conversations.update(convos =>
          convos.map(c => {
            if (c.uid === statusUpdate.conversationUid) {
              return {
                ...c,
                status: statusUpdate.isResolved ? 'resolved' : 'assigned',
              };
            }
            return c;
          })
        );
      })
    );

    this.subscriptions.add(
      this.signalRService.unseenConversationCount$.subscribe(unseen => {
        if (unseen.unSeenConversationlist) {
          this.conversations.update(convos =>
            convos.map(c => {
              const match = unseen.unSeenConversationlist.find(
                u => u.conversationUId === c.uid
              );
              if (match) {
                return { ...c, unreadCount: match.count };
              }
              return c;
            })
          );
        }
      })
    );

    this.subscriptions.add(
      this.signalRService.readReceipt$.subscribe(receipt => {
        this.messages.update(msgs =>
          msgs.map(m => {
            if (
              m.conversationUid === receipt.conversationUId &&
              (m.tempChatId === receipt.tempChatId ||
                m.conversationDetailId === receipt.conversationDetailId)
            ) {
              return { ...m, isRead: receipt.isSeen };
            }
            return m;
          })
        );
      })
    );

    this.subscriptions.add(
      this.signalRService.assignChat$.subscribe(assigned => {
        this.conversations.update(convos => {
          const exists = convos.find(c => c.uid === assigned.conversationUId);
          if (exists) {
            return convos.map(c =>
              c.uid === assigned.conversationUId
                ? {
                    ...c,
                    status: 'assigned' as const,
                    groupId: assigned.groupId,
                    groupName: assigned.groupName,
                    agentId: assigned.agentId,
                  }
                : c
            );
          }
          this.loadConversations();
          return convos;
        });
      })
    );

    this.subscriptions.add(
      this.signalRService.forceLogout$.subscribe(() => {
        this.authService.forceLogout();
      })
    );
  }

  loadConversations(): void {
    this.isLoadingConversations.set(true);

    const paginationFilter: PaginationFilter = {
      pageNumber: 1,
      pageSize: CONVERSATIONS_PAGE_SIZE,
      agentId: this.currentUser?.isSuperAdmin ? undefined : this.currentUser?.userId,
      isAdmin: this.currentUser?.isSuperAdmin ?? false,
    };

    this.subscriptions.add(
      this.chatService.getConversations(paginationFilter).subscribe({
        next: response => {
          if (response.isSuccess && response.result) {
            const mapped = response.result.map(m => this.mapMessageViewModelToConversation(m));
            this.conversations.set(mapped);
          }
          this.isLoadingConversations.set(false);
        },
        error: () => {
          this.snackBar.open('Failed to load conversations', 'Close', { duration: 4000 });
          this.isLoadingConversations.set(false);
        },
      })
    );
  }

  onConversationSelected(conversationUid: string): void {
    this.selectedConversationUid.set(conversationUid);
    this.loadMessages(conversationUid);
    this.sendReadReceipt(conversationUid);

    this.conversations.update(convos =>
      convos.map(c =>
        c.uid === conversationUid ? { ...c, unreadCount: 0 } : c
      )
    );
  }

  loadMessages(conversationUid: string): void {
    this.isLoadingMessages.set(true);

    this.subscriptions.add(
      this.chatService
        .getConversationsByUid(
          conversationUid,
          1,
          MESSAGES_PAGE_SIZE,
          this.currentUser?.userId
        )
        .subscribe({
          next: response => {
            if (response.isSuccess && response.result) {
              const mapped = response.result.map(vm =>
                this.mapConversationVMToChatMessage(vm)
              );
              this.messages.update(existing => {
                const other = existing.filter(m => m.conversationUid !== conversationUid);
                return [...other, ...mapped];
              });
            }
            this.isLoadingMessages.set(false);
          },
          error: () => {
            this.snackBar.open('Failed to load messages', 'Close', { duration: 4000 });
            this.isLoadingMessages.set(false);
          },
        })
    );
  }

  onSendMessage(content: string): void {
    const conversationUid = this.selectedConversationUid();
    const conversation = this.selectedConversation();
    if (!conversationUid || !content.trim() || !conversation) return;

    const tempChatId = `temp-${Date.now()}`;
    const timezone = Intl.DateTimeFormat().resolvedOptions().timeZone;

    const optimisticMessage: ChatMessage = {
      uid: tempChatId,
      conversationUid,
      senderName: this.currentUser?.fullName ?? 'Agent',
      senderType: 'agent',
      content: content.trim(),
      timestamp: new Date(),
      isRead: false,
      tempChatId,
    };
    this.messages.update(msgs => [...msgs, optimisticMessage]);

    this.conversations.update(convos =>
      convos.map(c =>
        c.uid === conversationUid
          ? { ...c, lastMessage: content.trim(), lastMessageTime: new Date() }
          : c
      )
    );

    const privateChat: PrivateChat = {
      customerId: conversation.customerId,
      agentId: this.currentUser?.userId ?? null,
      conversationUid,
      message: content.trim(),
      receiverConnectionId: '',
      receiverName: conversation.customerName,
      isFromWidget: false,
      type: 'text',
      groupId: conversation.groupId,
      conversationType: conversation.conversationType || 'webchat',
      documentOrignalname: '',
      documentName: '',
      documentType: '',
      icon: '',
      pageId: conversation.pageId || '',
      pageName: conversation.pageName || '',
      tempChatId,
      timezone,
      caption: '',
      conversationDetailId: 0,
    };

    this.signalRService.sendPrivateMessage(privateChat).catch(() => {
      this.snackBar.open('Failed to send message', 'Close', { duration: 4000 });
      this.messages.update(msgs => msgs.filter(m => m.uid !== tempChatId));
    });
  }

  onFileUploaded(file: File): void {
    const conversationUid = this.selectedConversationUid();
    if (!conversationUid) return;

    this.subscriptions.add(
      this.chatService.uploadFiles(conversationUid, [file]).subscribe({
        next: response => {
          if (response.isSuccess && response.result?.length) {
            const doc = response.result[0];
            const conversation = this.selectedConversation();
            if (!conversation) return;

            const tempChatId = `temp-${Date.now()}`;
            const timezone = Intl.DateTimeFormat().resolvedOptions().timeZone;

            const privateChat: PrivateChat = {
              customerId: conversation.customerId,
              agentId: this.currentUser?.userId ?? null,
              conversationUid,
              message: '',
              receiverConnectionId: '',
              receiverName: conversation.customerName,
              isFromWidget: false,
              type: doc.documentType || 'file',
              groupId: conversation.groupId,
              conversationType: conversation.conversationType || 'webchat',
              documentOrignalname: doc.documentOrignalname,
              documentName: doc.documentName,
              documentType: doc.documentType,
              icon: doc.icon,
              pageId: conversation.pageId || '',
              pageName: conversation.pageName || '',
              tempChatId,
              timezone,
              caption: '',
              conversationDetailId: 0,
            };

            this.signalRService.sendPrivateMessage(privateChat).catch(() => {
              this.snackBar.open('Failed to send file', 'Close', { duration: 4000 });
            });

            this.snackBar.open(`File "${file.name}" uploaded`, 'Close', { duration: 3000 });
          } else {
            this.snackBar.open('File upload failed', 'Close', { duration: 4000 });
          }
        },
        error: () => {
          this.snackBar.open('File upload failed', 'Close', { duration: 4000 });
        },
      })
    );
  }

  private sendReadReceipt(conversationUid: string): void {
    if (!this.currentUser) return;

    const currentMsgs = this.messages().filter(
      m => m.conversationUid === conversationUid && !m.isRead && m.senderType === 'customer'
    );

    const lastUnread = currentMsgs[currentMsgs.length - 1];
    if (lastUnread) {
      const receipt: ReadReceiptVM = {
        conversationUId: conversationUid,
        conversationDetailId: lastUnread.conversationDetailId ?? 0,
        tempChatId: lastUnread.tempChatId ?? '',
        isSeen: true,
        id: this.currentUser.userId,
        callerAppType: CALLER_APP_TYPE_WEB,
      };

      this.signalRService.readReceipt(receipt).catch(() => {});
    }
  }

  private handleIncomingMessage(msg: ConversationVM): void {
    const chatMessage = this.mapConversationVMToChatMessage(msg);

    const existingIndex = this.messages().findIndex(
      m => m.tempChatId && m.tempChatId === msg.tempChatId
    );

    if (existingIndex >= 0) {
      this.messages.update(msgs =>
        msgs.map((m, i) => (i === existingIndex ? chatMessage : m))
      );
    } else {
      this.messages.update(msgs => [...msgs, chatMessage]);
    }

    this.conversations.update(convos => {
      const existing = convos.find(c => c.uid === msg.conversationUid);
      if (existing) {
        return convos.map(c =>
          c.uid === msg.conversationUid
            ? {
                ...c,
                lastMessage: msg.content || (msg.files?.length ? '[Attachment]' : ''),
                lastMessageTime: new Date(msg.timestamp),
                unreadCount:
                  this.selectedConversationUid() === msg.conversationUid
                    ? c.unreadCount
                    : c.unreadCount + 1,
              }
            : c
        );
      }
      return convos;
    });

    if (
      msg.conversationUid === this.selectedConversationUid() &&
      chatMessage.senderType === 'customer'
    ) {
      this.sendReadReceipt(msg.conversationUid);
    }
  }

  private handleNotification(notification: MessageViewModel): void {
    const existing = this.conversations().find(
      c => c.uid === notification.conversationUid
    );

    if (existing) {
      this.conversations.update(convos =>
        convos.map(c =>
          c.uid === notification.conversationUid
            ? {
                ...c,
                lastMessage: notification.content || '',
                lastMessageTime: new Date(notification.timestamp),
                unreadCount: notification.count ?? c.unreadCount,
                status: this.mapStatusNumber(notification.status),
              }
            : c
        )
      );
    } else {
      const newConvo = this.mapMessageViewModelToConversation(notification);
      this.conversations.update(convos => [newConvo, ...convos]);
    }
  }

  private handleTypingIndicator(typing: IndicateTyping): void {
    const uid = typing.conversationUId;

    if (typing.isFromWidget && uid === this.selectedConversationUid()) {
      const typingMsgId = `typing-${uid}`;
      const alreadyShowing = this.messages().some(m => m.uid === typingMsgId);

      if (!alreadyShowing) {
        const typingMsg: ChatMessage = {
          uid: typingMsgId,
          conversationUid: uid,
          senderName: typing.name,
          senderType: 'customer',
          content: '',
          timestamp: new Date(),
          isRead: true,
          isTyping: true,
        };
        this.messages.update(msgs => [...msgs, typingMsg]);

        setTimeout(() => {
          this.messages.update(msgs => msgs.filter(m => m.uid !== typingMsgId));
        }, 3000);
      }
    }
  }

  private mapMessageViewModelToConversation(m: MessageViewModel): Conversation {
    return {
      uid: m.conversationUid,
      customerName: m.customerName || 'Unknown',
      lastMessage: m.content || '',
      lastMessageTime: new Date(m.timestamp),
      unreadCount: m.count ?? 0,
      status: this.mapStatusNumber(m.status),
      channel: this.mapSource(m.source, m.conversationType),
      customerId: m.customerId,
      conversationId: m.conversationId,
      agentId: m.fromUserId,
      groupId: m.groupId,
      groupName: m.groupName || '',
      pageId: m.pageId || '',
      pageName: m.pageName || '',
      conversationType: m.conversationType || 'webchat',
    };
  }

  private mapConversationVMToChatMessage(vm: ConversationVM): ChatMessage {
    const isAgent = !vm.isFromWidget && vm.sender !== 'system';
    const isSystem = vm.sender === 'system';

    const attachments: ChatAttachment[] = (vm.files || []).map((f, i) => ({
      uid: `${vm.tempChatId || vm.id}-file-${i}`,
      fileName: f.documentName,
      fileUrl: f.url,
      fileType: f.type || '',
      fileSize: 0,
    }));

    return {
      uid: vm.tempChatId || `msg-${vm.id}`,
      conversationUid: vm.conversationUid,
      senderName: isSystem ? 'System' : (isAgent ? (vm.sender || 'Agent') : vm.customerName),
      senderType: isSystem ? 'system' : (isAgent ? 'agent' : 'customer'),
      content: vm.content || '',
      timestamp: new Date(vm.timestamp),
      isRead: vm.isSeen ?? false,
      attachments: attachments.length > 0 ? attachments : undefined,
      conversationDetailId: vm.id,
      tempChatId: vm.tempChatId,
    };
  }

  private mapStatusNumber(status: number): 'new' | 'assigned' | 'resolved' {
    switch (status) {
      case 1:
        return 'assigned';
      case 2:
        return 'resolved';
      default:
        return 'new';
    }
  }

  private mapSource(source: string, conversationType: string): string {
    const src = (source || conversationType || '').toLowerCase();
    if (src.includes('whatsapp')) return 'whatsapp';
    if (src.includes('facebook') || src.includes('fb') || src.includes('messenger')) return 'facebook';
    if (src.includes('mobile')) return 'mobile';
    return 'webchat';
  }
}
