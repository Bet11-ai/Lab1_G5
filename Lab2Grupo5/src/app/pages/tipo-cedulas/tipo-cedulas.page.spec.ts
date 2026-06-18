import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TipoCedulasPage } from './tipo-cedulas.page';

describe('TipoCedulasPage', () => {
  let component: TipoCedulasPage;
  let fixture: ComponentFixture<TipoCedulasPage>;

  beforeEach(() => {
    fixture = TestBed.createComponent(TipoCedulasPage);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
