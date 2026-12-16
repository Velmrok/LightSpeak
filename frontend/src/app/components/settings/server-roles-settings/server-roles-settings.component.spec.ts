import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ServerRolesSettingsComponent } from './server-roles-settings.component';

describe('ServerRolesSettingsComponent', () => {
  let component: ServerRolesSettingsComponent;
  let fixture: ComponentFixture<ServerRolesSettingsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ServerRolesSettingsComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(ServerRolesSettingsComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
