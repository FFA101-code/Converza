import { Injectable, inject, NgZone } from '@angular/core';
import {
  HubConnection,
  HubConnectionBuilder,
  HubConnectionState,
  LogLevel,
} from '@microsoft/signalr';
import { BehaviorSubject, Subject } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  AssignedConversationNotify,
  ChatGroupChangedVM,
  ConversationStatusVM,
  ConversationVM,
  ConversationStatus,
  CustomerChatVM,
  EngageListener,
  IndicateTyping,
  MessageViewModel,
  PrivateChat,
  ReadReceiptVM,
  UnSeenConversation,
} from '../models';

export type ConnectionState = 'disconnected' | 'connecting' | 'connected' | 'reconnecting';

@Injectable({ providedIn: 'root' })
export class SignalRService {
  private readonly zone = inject(NgZone);
  private hubConnection: HubConnection | null = null;

  // ------------------------------------------------------------------
  // Connection state
  // ------------------------------------------------------------------

  private readonly connectionStateSubject = new BehaviorSubject<ConnectionState>('disconnected');
  readonly connectionState$ = this.connectionStateSubject.asObservable();

  // ------------------------------------------------------------------
  // Incoming event subjects
  // ------------------------------------------------------------------

  /** New message received (ReceiveMessage). */
  readonly messageReceived$ = new Subject<ConversationVM>();

  /** Notification received (Notifications). */
  readonly notification$ = new Subject<MessageViewModel>();

  /** Agent engaged a conversation (EngageListener). */
  readonly engageListener$ = new Subject<EngageListener>();

  /** Conversation status changed (ConversationStatusListener). */
  readonly conversationStatus$ = new Subject<ConversationStatusVM>();

  /** Read receipt received (ReadReceiptListener). */
  readonly readReceipt$ = new Subject<ReadReceiptVM>();

  /** Typing indicator received (TypingIndicatorListener). */
  readonly typingIndicator$ = new Subject<IndicateTyping>();

  /** Unseen conversation count update (UnSeenConversationCountListener). */
  readonly unseenConversationCount$ = new Subject<UnSeenConversation>();

  /** Force logout signal from server (ForceLogoutListener). */
  readonly forceLogout$ = new Subject<void>();

  /** Chat group changed (ChatGroupChangedListener). */
  readonly chatGroupChanged$ = new Subject<ChatGroupChangedVM>();

  /** Chat assigned (AssignChatListener). */
  readonly assignChat$ = new Subject<AssignedConversationNotify>();

  // ------------------------------------------------------------------
  // Connection management
  // ------------------------------------------------------------------

  startConnection(token: string): void {
    if (
      this.hubConnection &&
      this.hubConnection.state !== HubConnectionState.Disconnected
    ) {
      return;
    }

    this.connectionStateSubject.next('connecting');

    this.hubConnection = new HubConnectionBuilder()
      .withUrl(environment.hubUrl, {
        accessTokenFactory: () => token,
      })
      .withAutomaticReconnect([0, 2000, 5000, 10000, 30000])
      .configureLogging(LogLevel.Warning)
      .build();

    this.registerServerEvents();
    this.registerConnectionEvents();

    this.hubConnection
      .start()
      .then(() => {
        this.zone.run(() => this.connectionStateSubject.next('connected'));
      })
      .catch((err) => {
        console.error('SignalR connection error:', err);
        this.zone.run(() => this.connectionStateSubject.next('disconnected'));
      });
  }

  stopConnection(): void {
    if (this.hubConnection) {
      this.hubConnection.stop();
      this.connectionStateSubject.next('disconnected');
    }
  }

  // ------------------------------------------------------------------
  // Hub invocations (client -> server)
  // ------------------------------------------------------------------

  agentJoined(agentId: number, callerAppType: number, isReconnect = false): Promise<void> {
    return this.invoke('AgentJoined', agentId, callerAppType, isReconnect);
  }

  newChat(customerChat: CustomerChatVM): Promise<ConversationVM> {
    return this.invoke<ConversationVM>('NewChat', customerChat);
  }

  sendPrivateMessage(privateChat: PrivateChat): Promise<ConversationVM> {
    return this.invoke<ConversationVM>('SendPrivateMessage', privateChat);
  }

  assignChatToGroup(
    groupIds: number[],
    conversationId: number,
    groupName: string,
    agentId: number
  ): Promise<void> {
    return this.invoke('AssignChat', groupIds, conversationId, groupName, agentId);
  }

  indicateTyping(model: IndicateTyping): Promise<void> {
    return this.invoke('IndicateTyping', model);
  }

  readReceipt(model: ReadReceiptVM): Promise<void> {
    return this.invoke('ReadReceipt', model);
  }

  updateConversationStatus(model: ConversationStatus): Promise<void> {
    return this.invoke('UpdateConversationStatus', model);
  }

  syncMessages(customerId: number, lastConversationDetailId: number): Promise<void> {
    return this.invoke('SyncMessages', customerId, lastConversationDetailId);
  }

  // ------------------------------------------------------------------
  // Private helpers
  // ------------------------------------------------------------------

  private registerServerEvents(): void {
    if (!this.hubConnection) return;

    this.hubConnection.on('ReceiveMessage', (data: ConversationVM) => {
      this.zone.run(() => this.messageReceived$.next(data));
    });

    this.hubConnection.on('Notifications', (data: MessageViewModel) => {
      this.zone.run(() => this.notification$.next(data));
    });

    this.hubConnection.on('EngageListener', (data: EngageListener) => {
      this.zone.run(() => this.engageListener$.next(data));
    });

    this.hubConnection.on('ConversationStatusListener', (data: ConversationStatusVM) => {
      this.zone.run(() => this.conversationStatus$.next(data));
    });

    this.hubConnection.on('ReadReceiptListener', (data: ReadReceiptVM) => {
      this.zone.run(() => this.readReceipt$.next(data));
    });

    this.hubConnection.on('TypingIndicatorListener', (data: IndicateTyping) => {
      this.zone.run(() => this.typingIndicator$.next(data));
    });

    this.hubConnection.on('UnSeenConversationCountListener', (data: UnSeenConversation) => {
      this.zone.run(() => this.unseenConversationCount$.next(data));
    });

    this.hubConnection.on('ForceLogoutListener', () => {
      this.zone.run(() => this.forceLogout$.next());
    });

    this.hubConnection.on('ChatGroupChangedListener', (data: ChatGroupChangedVM) => {
      this.zone.run(() => this.chatGroupChanged$.next(data));
    });

    this.hubConnection.on('AssignChatListener', (data: AssignedConversationNotify) => {
      this.zone.run(() => this.assignChat$.next(data));
    });
  }

  private registerConnectionEvents(): void {
    if (!this.hubConnection) return;

    this.hubConnection.onreconnecting(() => {
      this.zone.run(() => this.connectionStateSubject.next('reconnecting'));
    });

    this.hubConnection.onreconnected(() => {
      this.zone.run(() => this.connectionStateSubject.next('connected'));
    });

    this.hubConnection.onclose(() => {
      this.zone.run(() => this.connectionStateSubject.next('disconnected'));
    });
  }

  private invoke<T = void>(methodName: string, ...args: unknown[]): Promise<T> {
    if (
      !this.hubConnection ||
      this.hubConnection.state !== HubConnectionState.Connected
    ) {
      return Promise.reject(new Error('SignalR hub is not connected.'));
    }
    return this.hubConnection.invoke<T>(methodName, ...args);
  }
}
