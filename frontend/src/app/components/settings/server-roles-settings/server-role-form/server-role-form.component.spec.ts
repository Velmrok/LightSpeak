import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ServerRoleFormComponent } from './server-role-form.component';

describe('ServerRoleFormComponent', () => {
  let component: ServerRoleFormComponent;
  let fixture: ComponentFixture<ServerRoleFormComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ServerRoleFormComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(ServerRoleFormComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
