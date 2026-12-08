export class ApiError extends Error {
  public readonly status: number
  public readonly errores: Record<string, string[]>

  constructor(message: string, status: number, errores: Record<string, string[]> = {}) {
    super(message)
    this.name = 'ApiError'
    this.status = status
    this.errores = errores
  }
}