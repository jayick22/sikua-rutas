import type { RutaRespuesta } from '../types/RutaRespuesta'
import styles from './ResultadoRuta.module.css'
import { ChevronDown, Clock3, MapPin, Route } from 'lucide-react'
interface ResultadoRutaProps {
    ruta: RutaRespuesta
}
import {
    CalendarDays,

    Footprints,
    Gauge,

    ShieldAlert,
} from 'lucide-react'


function formatearKilometros(kilometros: number): string {
    return `${kilometros.toLocaleString('es-MX', { maximumFractionDigits: 1 })} km`
}



function obtenerClaseCondicion(condicion: string | null): string {
    if (!condicion) return styles.condicionNeutral

    const normalizada = condicion
        .trim()
        .toLocaleLowerCase('es')
        .normalize('NFD')
        .replace(/[\u0300-\u036f]/g, '')

    if (normalizada.includes('buena') || normalizada.includes('transitable')) {
        return styles.condicionTransitable
    }

    if (normalizada.includes('regular') || normalizada.includes('precaucion')) {
        return styles.condicionPrecaucion
    }

    if (normalizada.includes('mala') || normalizada.includes('no transitable')) {
        return styles.condicionRiesgo
    }

    return styles.condicionNeutral
}

function formatearFecha(fecha: string): string | null {
    const valor = new Date(fecha)
    if (Number.isNaN(valor.getTime())) return null

    return new Intl.DateTimeFormat('es-MX', {
        day: 'numeric',
        month: 'short',
        year: 'numeric',
    }).format(valor)
}


export default function ResultadoRuta({ ruta }: ResultadoRutaProps) {
    const tituloRuta = ruta.nombrePersonalizado
        || `${ruta.nombreComunidadOrigen} → ${ruta.nombreComunidadDestino}`
    const fechaActualizacion = formatearFecha(ruta.fechaActualizacion)

    return (
        <article className={styles.tarjeta}>
            <header className={styles.encabezado}>
                <div>
                    <p className={styles.eyebrow}>RECORRIDO</p>
                    <h3>Tu camino, paso a paso</h3>
                    <p className={styles.nombreRuta}>{tituloRuta}</p>
                </div>

                <div className={styles.actualizacion}>
                    <span aria-hidden="true" />
                    <span>{fechaActualizacion ? `Actualizado ${fechaActualizacion}` : 'Ruta registrada'}</span>
                </div>
            </header>

            <div className={styles.resumen} aria-label="Resumen de la ruta">
                <div className={styles.datoResumen}>
                    <Route className={styles.iconoResumen} size={18} aria-hidden="true" />
                    <span className={styles.textoResumen}>
                        <strong>{formatearKilometros(ruta.distanciaTotalKm)}</strong>
                        <span>Distancia total</span>
                    </span>
                </div>

                <div className={styles.datoResumen}>
                    <Clock3 className={styles.iconoResumen} size={18} aria-hidden="true" />
                    <span className={styles.textoResumen}>
                        <strong className={styles.tiempoPendiente}>Pendiente de estimar</strong>
                        <span>Tiempo estimado</span>
                    </span>
                </div>

                <div className={styles.datoResumen}>
                    <MapPin className={styles.iconoResumen} size={18} aria-hidden="true" />
                    <span className={styles.textoResumen}>
                        <strong>{ruta.segmentos.length} {ruta.segmentos.length === 1 ? 'segmento' : 'segmentos'}</strong>
                        <span>{ruta.segmentos.length + 1} comunidades en el recorrido</span>
                    </span>
                </div>
            </div>

            <div className={styles.recorrido} aria-label="Recorrido por comunidades">
                <div className={`${styles.parada} ${styles.paradaInicio}`}>
                    <span className={`${styles.nodo} ${styles.nodoPrincipal}`} aria-hidden="true" />
                    <strong>{ruta.nombreComunidadOrigen}</strong>
                    <span className={styles.etiquetaParada}>Inicio</span>
                </div>

                {ruta.segmentos.map((segmento, indice) => {
                    const esUltimo = indice === ruta.segmentos.length - 1

                    return (
                        <div className={styles.etapa} key={segmento.idSegmento}>
                            <span className={styles.nodoTramo} aria-hidden="true" />

                            <div className={styles.detalleTramo}>
                                <div className={styles.infoDistancia}>
                                    <Route size={18} aria-hidden="true" />
                                    <span>
                                        <strong>{formatearKilometros(segmento.distanciaKm)}</strong>
                                        <small>{segmento.tipoCamino}</small>
                                    </span>
                                </div>

                                <div className={styles.infoMedios}>
                                    <span>Medios recomendados</span>
                                    <strong>
                                        {segmento.mediosTransporte.length > 0
                                            ? segmento.mediosTransporte.join(' · ')
                                            : 'Sin información'}
                                    </strong>
                                </div>

                                <span className={`${styles.condicion} ${obtenerClaseCondicion(segmento.condicionActual)}`}>
                                    {segmento.condicionActual || 'Sin dato de condición'}
                                </span>
                                <details className={styles.detalleExpandible}>
                                    <summary className={styles.botonDetalle}>
                                        <span>Detalles del tramo</span>
                                        <ChevronDown className={styles.iconoDetalle} size={16} aria-hidden="true" />
                                    </summary>

                                    <div className={styles.tarjetasDetalle}>
                                        <div className={styles.filaDatosDetalle}>
                                            <div className={styles.datoDetalle}>
                                                <strong>{formatearKilometros(segmento.distanciaKm)}</strong>
                                                <small>DISTANCIA</small>
                                            </div>
                                            <div className={styles.datoDetalle}>
                                                <strong>{segmento.tipoCamino || 'Sin información'}</strong>
                                                <small>TIPO DE CAMINO</small>
                                            </div>
                                        </div>

                                        <div className={styles.filaDatosDetalle}>
                                            <div className={styles.datoDetalle}>
                                                <strong>{segmento.dificultad || 'Sin información'}</strong>
                                                <small>DIFICULTAD</small>
                                            </div>
                                            <div className={styles.datoDetalle}>
                                                <strong>{segmento.condicionActual || 'Sin información'}</strong>
                                                <small>CONDICIÓN ACTUAL</small>
                                            </div>
                                        </div>

                                        <div className={`${styles.filaDatosDetalle} ${styles.filaDatoCompleto}`}>
                                            <div className={styles.datoDetalle}>
                                                <strong>
                                                    {segmento.fechaUltimaVerificacion
                                                        ? formatearFecha(segmento.fechaUltimaVerificacion) || 'Fecha no disponible'
                                                        : 'Sin fecha registrada'}
                                                </strong>
                                                <small>ÚLTIMA VERIFICACIÓN</small>
                                            </div>
                                        </div>
                                    </div>
                                </details>

                            </div>

                            <div className={`${styles.parada} ${styles.paradaDestino}`}>
                                <span
                                    className={`${styles.nodo} ${esUltimo ? styles.nodoPrincipal : styles.nodoIntermedio}`}
                                    aria-hidden="true"
                                />
                                <strong>{segmento.nombreComunidadDestino}</strong>
                                {esUltimo && <span className={styles.etiquetaParada}>Destino</span>}
                            </div>
                        </div>
                    )
                })}
            </div>
        </article>
    )
}