import { ComponentFixture, TestBed } from '@angular/core/testing';
import { AddChannelButtonComponent } from './add-channel-button.component';

describe('AddChannelButtonComponent', () => {
  let component: AddChannelButtonComponent;
  let fixture: ComponentFixture<AddChannelButtonComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AddChannelButtonComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(AddChannelButtonComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
