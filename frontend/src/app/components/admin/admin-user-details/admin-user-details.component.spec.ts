import { ComponentFixture, TestBed } from '@angular/core/testing';
import { AdminUserDetailsComponent } from './admin-user-details.component';

describe('AdminUserDetailsComponent', () => {
  let component: AdminUserDetailsComponent;
  let fixture: ComponentFixture<AdminUserDetailsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdminUserDetailsComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(AdminUserDetailsComponent);
    fixture.componentRef.setInput('userId', 'user-id');
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
