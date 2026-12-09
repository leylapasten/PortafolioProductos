import { Component, signal } from '@angular/core';

interface Producto {
  id: number;
  nombre: string;
  precio: number;
}

@Component({
  selector: 'app-productos',
  imports: [],
  templateUrl: './productos.html',
  styleUrl: './productos.css',
})
export class Productos {
  productos = signal<Producto[]>([
    { id: 1, nombre: 'Mouse', precio: 8990 },
    { id: 2, nombre: 'Teclado', precio: 15990 },
    { id: 3, nombre: 'Monitor', precio: 129990 },
  ]);
}