import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ServersAddBtnComponent } from './servers-add-btn.component';

describe('ServersAddBtnComponent', () => {
  let component: ServersAddBtnComponent;
  let fixture: ComponentFixture<ServersAddBtnComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ServersAddBtnComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(ServersAddBtnComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
