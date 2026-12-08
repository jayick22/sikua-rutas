import { getJson } from '../../../shared/services/api/httpClient'
import type { Comunidad } from '../types/Comunidad'

export async function obtenerComunidades(signal?: AbortSignal): Promise<Comunidad[]> {
  const comunidades = await getJson<Comunidad[]>('/api/comunidades', signal)
  return comunidades.filter(comunidad => comunidad.activa)
}