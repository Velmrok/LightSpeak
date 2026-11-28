import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ServerAvatarComponent } from './server-avatar.component';

describe('ServerAvatarComponent', () => {
  let component: ServerAvatarComponent;
  let fixture: ComponentFixture<ServerAvatarComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ServerAvatarComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(ServerAvatarComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
