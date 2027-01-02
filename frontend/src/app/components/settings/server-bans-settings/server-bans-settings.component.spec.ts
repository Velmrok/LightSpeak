import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ServerBansSettingsComponent } from './server-bans-settings.component';

describe('ServerBansSettingsComponent', () => {
  let component: ServerBansSettingsComponent;
  let fixture: ComponentFixture<ServerBansSettingsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ServerBansSettingsComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(ServerBansSettingsComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
