import { ComponentFixture, TestBed } from '@angular/core/testing';
import { MemberActionDialogComponent } from './member-action-dialog.component';

describe('MemberActionDialogComponent', () => {
  let component: MemberActionDialogComponent;
  let fixture: ComponentFixture<MemberActionDialogComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MemberActionDialogComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(MemberActionDialogComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
