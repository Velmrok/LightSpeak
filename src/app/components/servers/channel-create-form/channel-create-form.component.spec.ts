import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ChannelCreateFormComponent } from './channel-create-form.component';


describe('ChannelCreateFormComponent', () => {
  let component: ChannelCreateFormComponent;
  let fixture: ComponentFixture<ChannelCreateFormComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ChannelCreateFormComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(ChannelCreateFormComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
