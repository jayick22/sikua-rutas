import { useEffect, useState } from 'react'
import { ApiError } from '../../../shared/services/api/ApiError'
import { obtenerComunidades } from '../api/comunidadesApi'
import type { Comunidad } from '../types/Comunidad'

interface EstadoComunidades {
  comunidades: Comunidad[]
  cargando: boolean
  error: string | null
}

export function useComunidades() {
  const [estado, setEstado] = useState<EstadoComunidades>({
    comunidades: [],
    cargando: true,
    error: null,
  })

  useEffect(() => {
    const controller = new AbortController()

    obtenerComunidades(controller.signal)
      .then(comunidades => setEstado({ comunidades, cargando: false, error: null }))
      .catch(error => {
        if (error instanceof DOMException && error.name === 'AbortError') return

        const mensaje = error instanceof ApiError
          ? error.message
          : 'No se pudieron cargar las comunidades.'

        setEstado({ comunidades: [], cargando: false, error: mensaje })
      })

    return () => controller.abort()
  }, [])

  return estado
}
