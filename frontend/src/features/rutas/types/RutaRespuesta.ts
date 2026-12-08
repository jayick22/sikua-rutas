export interface SegmentoEnRuta {
    idSegmento: number
    orden: number
    sentido: string
    comunidadOrigen: number
    nombreComunidadOrigen: string
    comunidadDestino: number
    nombreComunidadDestino: string
    distanciaKm: number
    tipoCamino: string
    mediosTransporte: string[]
    dificultad: string | null
    condicionActual: string | null
    caracteristicas: string[]
    observaciones: string | null
    fechaUltimaVerificacion: string | null
    geometria: {
        type: string
        coordinates: number[][]
    } | null
}


export interface RutaRespuesta {
  idRuta: number
  comunidadOrigen: number
  nombreComunidadOrigen: string
  comunidadDestino: number
  nombreComunidadDestino: string
  nombrePersonalizado: string | null
  descripcion: string | null
  observaciones: string | null
  esPrincipal: boolean
  activa: boolean
  distanciaTotalKm: number
  fechaCreacion: string
  fechaActualizacion: string
  segmentos: SegmentoEnRuta[]
}
