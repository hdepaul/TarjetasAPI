import { ComponentFixture, TestBed } from '@angular/core/testing';

import { HistorialGrid } from './historial-grid';

describe('HistorialGrid', () => {
  let component: HistorialGrid;
  let fixture: ComponentFixture<HistorialGrid>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [HistorialGrid]
    })
    .compileComponents();

    fixture = TestBed.createComponent(HistorialGrid);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
