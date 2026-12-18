
import { Directive, ElementRef, Input, OnChanges, Renderer2 } from '@angular/core';

@Directive({
  selector: '[appTrendingMovie]',
  standalone: true
})
export class TrendingMovie implements OnChanges {

  @Input() appTrendingMovie: number = 0;

  constructor(
    private element: ElementRef,
    private renderer: Renderer2
  ) {}

  ngOnChanges(): void {

    if (this.appTrendingMovie >= 8.5) {

      this.renderer.setStyle(
        this.element.nativeElement,
        'border',
        '3px solid #ffc107'
      );

      this.renderer.setStyle(
        this.element.nativeElement,
        'boxShadow',
        '0 0 12px rgba(255, 193, 7, 0.5)'
      );

    } else {

      this.renderer.removeStyle(
        this.element.nativeElement,
        'border'
      );

      this.renderer.removeStyle(
        this.element.nativeElement,
        'boxShadow'
      );

    }
  }
}
