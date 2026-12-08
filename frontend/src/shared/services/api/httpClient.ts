import { ApiError } from './ApiError'

type ProblemDetails = {
  title?: string
  detail?: string
  errors?: Record<string, string[]>
}

function obtenerMensaje(status: number): string {
  if (status === 400) return 'Revisa los datos e intenta nuevamente.'
  if (status === 401 || status === 403) return 'No tienes acceso a esta información.'
  if (status === 404) return 'No se encontró la información solicitada.'
  if (status >= 500) return 'Ocurrió un problema en el servidor. Intenta más tarde.'
  return 'No se pudo completar la solicitud.'
}

export async function getJson<T>(ruta: string, signal?: AbortSignal): Promise<T> {
  let respuesta: Response

  try {
    respuesta = await fetch(ruta, {
      method: 'GET',
      headers: { Accept: 'application/json' },
      signal,
    })
  } catch (error) {
    if (error instanceof DOMException && error.name === 'AbortError') throw error
    throw new ApiError('No se pudo conectar con el servidor. Revisa tu conexión.', 0)
  }

  const texto = await respuesta.text()
  let contenido: ProblemDetails | undefined

  if (texto) {
    try {
      contenido = JSON.parse(texto) as ProblemDetails
    } catch {
      if (respuesta.ok) throw new ApiError('El servidor devolvió una respuesta no válida.', respuesta.status)
    }
  }

  if (!respuesta.ok) {
    throw new ApiError(obtenerMensaje(respuesta.status), respuesta.status, contenido?.errors)
  }

  if (!texto) throw new ApiError('El servidor devolvió una respuesta vacía.', respuesta.status)
  return contenido as T
}