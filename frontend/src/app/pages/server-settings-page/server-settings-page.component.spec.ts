import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ServerSettingsPageComponent } from './server-settings-page.component';

describe('ServerSettingsPageComponent', () => {
  let component: ServerSettingsPageComponent;
  let fixture: ComponentFixture<ServerSettingsPageComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ServerSettingsPageComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(ServerSettingsPageComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
