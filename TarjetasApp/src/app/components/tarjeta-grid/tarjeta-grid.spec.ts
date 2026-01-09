import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TarjetaGrid } from './tarjeta-grid';

describe('TarjetaGrid', () => {
  let component: TarjetaGrid;
  let fixture: ComponentFixture<TarjetaGrid>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TarjetaGrid]
    })
    .compileComponents();

    fixture = TestBed.createComponent(TarjetaGrid);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
