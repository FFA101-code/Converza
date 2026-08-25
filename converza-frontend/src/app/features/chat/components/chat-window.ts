import {
  Component,
  input,
  output,
  signal,
  inject,
  ElementRef,
  viewChild,
  AfterViewChecked,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatProgressBarModule } from '@angular/material/progress-bar';

import { ChatMessage, ChatAttachment } from '../chat';

@Component({
  selector: 'app-chat-window',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatToolbarModule,
    MatIconModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatTooltipModule,
    MatProgressBarModule,
  ],
  templateUrl: './chat-window.html',
  styleUrl: './chat-window.scss',
})
export class ChatWindow implements AfterViewChecked {
  conversationUid = input.required<string>();
  messages = input.required<ChatMessage[]>();
  customerName = input<string>('');
  channel = input<string>('');

  messageSent = output<string>();
  fileUploaded = output<File>();

  messageInput = signal('');
  isTyping = signal(false);
  isUploading = signal(false);

  private messagesContainer = viewChild<ElementRef>('messagesContainer');
  private fileInput = viewChild<ElementRef>('fileInput');
  private shouldScrollToBottom = true;

  ngAfterViewChecked(): void {
    if (this.shouldScrollToBottom) {
      this.scrollToBottom();
    }
  }

  sendMessage(): void {
    const content = this.messageInput().trim();
    if (!content) return;

    this.messageSent.emit(content);
    this.messageInput.set('');
    this.shouldScrollToBottom = true;
  }

  onKeyDown(event: KeyboardEvent): void {
    if (event.key === 'Enter' && !event.shiftKey) {
      event.preventDefault();
      this.sendMessage();
    }
  }

  triggerFileUpload(): void {
    const input = this.fileInput();
    if (input) {
      input.nativeElement.click();
    }
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      const file = input.files[0];
      this.isUploading.set(true);
      this.fileUploaded.emit(file);
      // Reset after brief delay
      setTimeout(() => {
        this.isUploading.set(false);
        input.value = '';
      }, 1000);
    }
  }

  markAsRead(): void {
    // TODO: integrate with ChatService.markAsRead()
  }

  isImageAttachment(attachment: ChatAttachment): boolean {
    return attachment.fileType.startsWith('image/');
  }

  formatFileSize(bytes: number): string {
    if (bytes < 1024) return `${bytes} B`;
    if (bytes < 1048576) return `${(bytes / 1024).toFixed(1)} KB`;
    return `${(bytes / 1048576).toFixed(1)} MB`;
  }

  getChannelLabel(channel: string): string {
    switch (channel) {
      case 'whatsapp':
        return 'WhatsApp';
      case 'facebook':
        return 'Facebook';
      case 'webchat':
        return 'Web Chat';
      default:
        return channel;
    }
  }

  private scrollToBottom(): void {
    const container = this.messagesContainer();
    if (container) {
      const el = container.nativeElement;
      el.scrollTop = el.scrollHeight;
    }
  }
}
