import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ServersCreateFormComponent } from './servers-create-form.component';

describe('ServersCreateFormComponent', () => {
  let component: ServersCreateFormComponent;
  let fixture: ComponentFixture<ServersCreateFormComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ServersCreateFormComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(ServersCreateFormComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
