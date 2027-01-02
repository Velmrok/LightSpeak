import { ComponentFixture, TestBed } from '@angular/core/testing';
import { MemberRolesDialogComponent } from './member-roles-dialog.component';

describe('MemberRolesDialogComponent', () => {
  let component: MemberRolesDialogComponent;
  let fixture: ComponentFixture<MemberRolesDialogComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MemberRolesDialogComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(MemberRolesDialogComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
