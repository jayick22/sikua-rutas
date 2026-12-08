import { getJson } from '../../../shared/services/api/httpClient'
import type { RutaRespuesta } from '../types/RutaRespuesta'


export function buscarRutas(origenId:number, destinoId:number, signal?: AbortSignal): Promise<RutaRespuesta[]> {
    const parametros = new URLSearchParams({
        origen:String(origenId),
        destino:String(destinoId)
    })
    return getJson<RutaRespuesta[]>(`/api/rutas/buscar?${parametros}`, signal)
}

