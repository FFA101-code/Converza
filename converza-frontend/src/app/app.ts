import { Component, inject, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { AsyncPipe } from '@angular/common';
import { MatSidenavModule } from '@angular/material/sidenav';
import { map } from 'rxjs';
import { AuthService } from './core/services/auth.service';
import { SidebarComponent } from './shared/components/sidebar/sidebar';
import { HeaderComponent } from './shared/components/header/header';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [
    RouterOutlet,
    AsyncPipe,
    MatSidenavModule,
    SidebarComponent,
    HeaderComponent,
  ],
  templateUrl: './app.html',
  styleUrl: './app.scss',
})
export class App {
  private readonly authService = inject(AuthService);

  readonly isLoggedIn$ = this.authService.currentUser$.pipe(
    map((user) => !!user && this.authService.isLoggedIn())
  );
  readonly isSidenavExpanded = signal(true);

  toggleSidenav(): void {
    this.isSidenavExpanded.update((v) => !v);
  }
}
