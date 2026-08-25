import { Component, input, output, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatListModule } from '@angular/material/list';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatIconModule } from '@angular/material/icon';
import { MatBadgeModule } from '@angular/material/badge';
import { MatTabsModule } from '@angular/material/tabs';

import { Conversation } from '../chat';

@Component({
  selector: 'app-conversation-list',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatListModule,
    MatFormFieldModule,
    MatInputModule,
    MatIconModule,
    MatBadgeModule,
    MatTabsModule,
  ],
  templateUrl: './conversation-list.html',
  styleUrl: './conversation-list.scss',
})
export class ConversationList {
  conversations = input.required<Conversation[]>();
  selectedConversationUid = input<string | null>(null);
  conversationSelected = output<string>();

  searchQuery = signal('');
  activeTabIndex = signal(0);

  statusFilters: Array<{ label: string; value: 'all' | 'new' | 'assigned' | 'resolved' }> = [
    { label: 'All', value: 'all' },
    { label: 'New', value: 'new' },
    { label: 'Assigned', value: 'assigned' },
    { label: 'Resolved', value: 'resolved' },
  ];

  filteredConversations = computed(() => {
    const query = this.searchQuery().toLowerCase();
    const statusFilter = this.statusFilters[this.activeTabIndex()].value;
    let result = this.conversations();

    if (statusFilter !== 'all') {
      result = result.filter(c => c.status === statusFilter);
    }

    if (query) {
      result = result.filter(
        c =>
          c.customerName.toLowerCase().includes(query) ||
          c.lastMessage.toLowerCase().includes(query)
      );
    }

    return result.sort(
      (a, b) => new Date(b.lastMessageTime).getTime() - new Date(a.lastMessageTime).getTime()
    );
  });

  onSearchChange(value: string): void {
    this.searchQuery.set(value);
  }

  onTabChange(index: number): void {
    this.activeTabIndex.set(index);
  }

  selectConversation(uid: string): void {
    this.conversationSelected.emit(uid);
  }

  getTimeLabel(date: Date): string {
    const now = new Date();
    const diff = now.getTime() - new Date(date).getTime();
    const minutes = Math.floor(diff / 60000);
    const hours = Math.floor(diff / 3600000);
    const days = Math.floor(diff / 86400000);

    if (minutes < 1) return 'Just now';
    if (minutes < 60) return `${minutes}m ago`;
    if (hours < 24) return `${hours}h ago`;
    if (days < 7) return `${days}d ago`;
    return new Date(date).toLocaleDateString();
  }

  getChannelIcon(channel: string): string {
    switch (channel) {
      case 'whatsapp':
        return 'chat';
      case 'facebook':
        return 'facebook';
      case 'webchat':
        return 'language';
      default:
        return 'message';
    }
  }
}
