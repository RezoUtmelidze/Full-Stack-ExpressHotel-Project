import { NgFor, NgIf } from '@angular/common';
import {
  Component,
  ElementRef,
  EventEmitter,
  HostListener,
  OnDestroy,
  OnInit,
  Output,
  signal,
} from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { of, Subject } from 'rxjs';
import { catchError, debounceTime, distinctUntilChanged, switchMap, takeUntil } from 'rxjs/operators';
import { AuthService } from '../../core/Services/auth.service';
import { HotelService } from '../../core/Services/hotel.service';
import { HotelModel } from '../../Models/Hotel/Hotel.model';
import { LocationModel } from '../../Models/Location.model';

@Component({
  selector: 'app-header',
  templateUrl: './header.component.html',
  styleUrl: './header.component.scss',
  standalone: true,
  imports: [NgFor, NgIf, RouterLink, RouterLinkActive],
})
export class HeaderComponent implements OnInit, OnDestroy {
  @Output() hotelSelected = new EventEmitter<HotelModel | null>();

  readonly session: AuthService['session'];
  readonly canManage: AuthService['canManage'];

  isDropdownOpen = signal(false);
  isProfileMenuOpen = signal(false);
  SearchText = signal('');
  SearchedHotels = signal<HotelModel[]>([]);
  IsSearching = signal(false);
  IsSearchOpen = signal(false);
  SearchErrorMessage = signal('');

  private readonly searchSubject = new Subject<string>();
  private readonly destroy$ = new Subject<void>();

  constructor(
    private hotelService: HotelService,
    private authService: AuthService,
    private elementRef: ElementRef<HTMLElement>
  ) {
    this.session = authService.session;
    this.canManage = authService.canManage;
  }

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent): void {
    const target = event.target as Node | null;
    if (target && !this.elementRef.nativeElement.contains(target)) {
      this.IsSearchOpen.set(false);
      this.isProfileMenuOpen.set(false);
      this.isDropdownOpen.set(false);
    }
  }

  ngOnInit(): void {
    this.searchSubject
      .pipe(
        debounceTime(400),
        distinctUntilChanged(),
        switchMap(value => {
          const terms = value
            .split(',')
            .map(term => term.trim())
            .filter(term => term.length > 0)
            .slice(0, 3);

          if (terms.length === 0) {
            this.IsSearching.set(false);
            this.SearchedHotels.set([]);
            this.SearchErrorMessage.set('');
            return of(null);
          }

          this.IsSearching.set(true);
          this.SearchErrorMessage.set('');
          const fallback = value.trim();
          const location: LocationModel = {
            country: terms[0] ?? fallback,
            city: terms[1] ?? fallback,
            address: terms[2] ?? fallback,
          };

          return this.hotelService.GetHotelsByLocation(location).pipe(
            catchError(error => {
              console.error('Hotel search failed:', error);
              this.SearchErrorMessage.set('Hotel search is unavailable. Please try again.');
              return of(null);
            })
          );
        }),
        takeUntil(this.destroy$)
      )
      .subscribe({
        next: response => {
          this.IsSearching.set(false);
          if (!response) {
            return;
          }

          if (!response.status) {
            this.SearchedHotels.set([]);
            this.SearchErrorMessage.set(
              response.errors?.join(' ') || 'Hotel search failed. Please try again.'
            );
            return;
          }

          this.SearchedHotels.set(response.data ?? []);
          this.SearchErrorMessage.set(this.SearchedHotels().length === 0 ? 'No hotels found.' : '');
        },
      });
  }

  onSearchChange(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.SearchText.set(input.value);
    this.IsSearchOpen.set(input.value.trim().length > 0);
    if (!this.IsSearchOpen()) {
      this.SearchedHotels.set([]);
      this.SearchErrorMessage.set('');
      this.hotelSelected.emit(null);
    }
    this.searchSubject.next(input.value);
  }

  onSearchFocus(event: FocusEvent): void {
    const input = event.target as HTMLInputElement;
    this.IsSearchOpen.set(input.value.trim().length > 0);
  }

  clearSearch(): void {
    this.SearchText.set('');
    this.SearchedHotels.set([]);
    this.SearchErrorMessage.set('');
    this.IsSearchOpen.set(false);
    this.hotelSelected.emit(null);
    this.searchSubject.next('');
  }

  selectHotel(hotel: HotelModel): void {
    this.hotelSelected.emit(hotel);
    this.SearchText.set(
      hotel.name || [hotel.country, hotel.city, hotel.address].filter(Boolean).join(', ')
    );
    this.IsSearchOpen.set(false);
    this.SearchedHotels.set([]);
    this.SearchErrorMessage.set('');
  }

  closeSearchResults(): void {
    this.IsSearchOpen.set(false);
  }

  toggleDropdown(): void {
    this.isDropdownOpen.update(open => !open);
  }

  toggleProfileMenu(): void {
    this.isProfileMenuOpen.update(open => !open);
    this.isDropdownOpen.set(false);
  }

  logout(): void {
    this.isProfileMenuOpen.set(false);
    this.authService.Logout();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
