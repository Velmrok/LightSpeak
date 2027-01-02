import { ComponentFixture, TestBed } from '@angular/core/testing';
import { InviteCreateFormComponent } from './invite-create-form.component';

describe('InviteCreateFormComponent', () => {
  let component: InviteCreateFormComponent;
  let fixture: ComponentFixture<InviteCreateFormComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [InviteCreateFormComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(InviteCreateFormComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
