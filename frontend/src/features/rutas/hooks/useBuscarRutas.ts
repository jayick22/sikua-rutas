import { useCallback, useEffect, useRef, useState } from 'react'
import { ApiError } from '../../../shared/services/api/ApiError'
import { buscarRutas } from '../api/rutasApi'
import type { RutaRespuesta } from '../types/RutaRespuesta'

export function useBuscarRutas() {
    const [rutas, setRutas] = useState<RutaRespuesta[] | null>(null)
    const [cargando, setCargando] = useState(false)
    const [error, setError] = useState<string | null>(null)
    const controllerRef = useRef<AbortController | null>(null)

    const limpiar = useCallback(() => {
        controllerRef.current?.abort()
        controllerRef.current = null
        setRutas(null)
        setCargando(false)
        setError(null)
    }, [])

    const buscar = useCallback(async (origenId: number, destinoId: number) => {
        controllerRef.current?.abort()

        const controller = new AbortController()
        controllerRef.current = controller
        setRutas(null)
        setError(null)
        setCargando(true)

        try {
            const resultado = await buscarRutas(origenId, destinoId, controller.signal)
            setRutas(resultado)
        } catch (error) {
            if (error instanceof DOMException && error.name === 'AbortError') return

            setError(error instanceof ApiError ? error.message : 'No se pudieron consultar las rutas.')
        } finally {
            if (!controller.signal.aborted) {
                controllerRef.current = null
                setCargando(false)
            }
        }
    }, [])

    useEffect(() => () => controllerRef.current?.abort(), [])

    return { rutas, cargando, error, buscar, limpiar }
}