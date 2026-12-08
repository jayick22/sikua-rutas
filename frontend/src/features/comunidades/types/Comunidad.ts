export interface Comunidad {
  idComunidad: number
  nombre: string
  nombreAlternativo: string | null
  descripcion: string | null
  observaciones: string | null
  activa: boolean
  fechaCreacion: string
  fechaActualizacion: string
  longitud: number | null
  latitud: number | null
}