interface props{
successMessage:string|null
errorMessage:string|null
}

const DashboardMessageges = ({successMessage,errorMessage}:props) => {
  return (
     <section className="rounded-lg border border-slate-200 bg-white p-6 shadow-sm">
        <div>
          <h1 className="text-lg font-bold text-slate-900">Gebruikers beheren</h1>
          <p className="mt-1 text-sm text-slate-600">
            Maak gebruikers aan en verwijder bestaande gebruikers.
          </p>
        </div>

        {errorMessage && (
          <div
            role="alert"
            className="mt-4 rounded-md border border-red-200 bg-red-50 p-3 text-sm text-red-800"
          >
            {errorMessage}
          </div>
        )}

        {successMessage && (
          <div
            role="status"
            className="mt-4 rounded-md border border-emerald-200 bg-emerald-50 p-3 text-sm text-emerald-800"
          >
            {successMessage}
          </div>
        )}
      </section>
  )
}

export default DashboardMessageges