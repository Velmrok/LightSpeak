import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ServerIndexComponent } from './server-index.component';

describe('ServerIndexComponent', () => {
  let component: ServerIndexComponent;
  let fixture: ComponentFixture<ServerIndexComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ServerIndexComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(ServerIndexComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
