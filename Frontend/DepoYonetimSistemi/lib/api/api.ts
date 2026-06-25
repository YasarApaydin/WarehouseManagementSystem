const API_URL = "https://localhost:7028/api"

export async function apiFetch<T>(
  endpoint: string,
  options?: RequestInit
): Promise<T> {

  const response = await fetch(`${API_URL}${endpoint}`, {
    headers: {
      "Content-Type": "application/json",
    },
    ...options,
  })

  const result = await response.json()

if (!response.ok) {
  console.log(result)
  throw new Error(JSON.stringify(result))
}

  return result
}