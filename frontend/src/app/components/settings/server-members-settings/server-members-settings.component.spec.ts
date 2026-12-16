import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ServerMembersSettingsComponent } from './server-members-settings.component';

describe('ServerMembersSettingsComponent', () => {
  let component: ServerMembersSettingsComponent;
  let fixture: ComponentFixture<ServerMembersSettingsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ServerMembersSettingsComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(ServerMembersSettingsComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
