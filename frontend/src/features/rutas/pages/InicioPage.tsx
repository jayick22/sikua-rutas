import styles from './InicioPage.module.css'
import { useComunidades } from '../../comunidades/hooks/useComunidades'
import { useState } from 'react'
import { Search } from 'lucide-react'
import { useBuscarRutas } from '../hooks/useBuscarRutas'
import ResultadoRuta from '../components/ResultadoRuta'

export default function InicioPage() {

    const { comunidades, cargando: cargandoComunidades, error: errorComunidades } = useComunidades()
    const [origenId, setOrigenId] = useState('')
    const [destinoId, setDestinoId] = useState('')
    const busqueda = useBuscarRutas()

    function enviarBusqueda(event: React.FormEvent<HTMLFormElement>) {
        event.preventDefault()
        if (!origenId || !destinoId || origenId === destinoId) return
        void busqueda.buscar(Number(origenId), Number(destinoId))
    }

    function cambiarOrigen(valor: string) {
        setOrigenId(valor)
        if (valor === destinoId) setDestinoId('')
        busqueda.limpiar()
    }

    function cambiarDestino(valor: string) {
        setDestinoId(valor)
        busqueda.limpiar()
    }

    const seleccionInvalida = !origenId || !destinoId || origenId === destinoId

    return (
        <>
            <section className={styles.hero} aria-labelledby="inicio-titulo">
                <p className={styles.eyebrow}>SIKUA RUTAS · CHIRRIPÓ</p>
                <h1 id="inicio-titulo">¿A dónde quieres ir?</h1>
                <p className={styles.description}>
                    Consulta los recorridos registrados entre comunidades y conoce la información de cada tramo.
                </p>

                <form className={styles.busqueda} onSubmit={enviarBusqueda}>
                    {cargandoComunidades && <p role="status">Cargando comunidades…</p>}
                    {errorComunidades && <p className={styles.error} role="alert">{errorComunidades}</p>}

                    {!cargandoComunidades && !errorComunidades && comunidades.length === 0 && (
                        <p role="status">Todavía no hay comunidades activas para consultar.</p>
                    )}

                    {!cargandoComunidades && !errorComunidades && comunidades.length > 0 && (
                        <div className={styles.busquedaContenido}>
                            <label className={styles.campo}>
                                <span className={`${styles.marcador} ${styles.marcadorOrigen}`} aria-hidden="true" />
                                <span className={styles.campoTexto}>
                                    <span className={styles.campoEtiqueta}>Desde</span>
                                    <select required value={origenId} onChange={event => cambiarOrigen(event.target.value)}>
                                        <option value="">Selecciona una comunidad</option>
                                        {comunidades.map(comunidad => (
                                            <option key={comunidad.idComunidad} value={comunidad.idComunidad}>
                                                {comunidad.nombre}
                                            </option>
                                        ))}
                                    </select>
                                </span>
                            </label>

                            <label className={styles.campo}>
                                <span className={`${styles.marcador} ${styles.marcadorDestino}`} aria-hidden="true" />
                                <span className={styles.campoTexto}>
                                    <span className={styles.campoEtiqueta}>Hasta</span>
                                    <select required value={destinoId} onChange={event => cambiarDestino(event.target.value)}>
                                        <option value="">Selecciona una comunidad</option>
                                        {comunidades.map(comunidad => (
                                            <option
                                                key={comunidad.idComunidad}
                                                value={comunidad.idComunidad}
                                                disabled={String(comunidad.idComunidad) === origenId}
                                            >
                                                {comunidad.nombre}
                                            </option>
                                        ))}
                                    </select>
                                </span>
                            </label>

                            <button className={styles.botonBuscar} type="submit" disabled={seleccionInvalida || busqueda.cargando}>
                                <Search size={19} aria-hidden="true" />
                                <span>{busqueda.cargando ? 'Buscando…' : 'Buscar ruta'}</span>
                            </button>
                        </div>
                    )}
                </form>
            </section>

            {busqueda.cargando && (
                <p className={styles.estadoConsulta} role="status">Buscando rutas registradas…</p>
            )}

            {busqueda.error && (
                <p className={styles.errorConsulta} role="alert">{busqueda.error}</p>
            )}

            {busqueda.rutas?.length === 0 && (
                <p className={styles.estadoConsulta} role="status">
                    No encontramos rutas registradas entre esas comunidades.
                </p>
            )}

            {busqueda.rutas && busqueda.rutas.length > 0 && (
                <section className={styles.resultados} aria-labelledby="resultados-titulo">
                    <div className={styles.encabezadoResultados}>
                        <h2 id="resultados-titulo">Rutas disponibles</h2>
                        <span>{busqueda.rutas.length} {busqueda.rutas.length === 1 ? 'ruta' : 'rutas'}</span>
                    </div>

                    {busqueda.rutas.map(ruta => (
                        <ResultadoRuta key={ruta.idRuta} ruta={ruta} />
                    ))}
                </section>
            )}
        </>
    )
}