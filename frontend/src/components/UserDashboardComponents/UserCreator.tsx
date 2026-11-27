import axios from 'axios';
import { ErrorMessage, Field, Form, Formik, type FormikHelpers } from 'formik'
import  { useState } from 'react'
import { useAuth } from 'react-oidc-context';
const ID_SERVER_BASE_URL = import.meta.env.VITE_ID_SERVER_BASE_URL ?? 'https://localhost:5001';
const API_BASE_URL = `${ID_SERVER_BASE_URL}/api/users`;

type User = {
  id: string;
  userName: string;
  email: string;
  role: string;
};

type CreateUserValues = {
  name: string;
  email: string;
  password: string;
  role: string;
};

const initialValues: CreateUserValues = {
  name: '',
  email: '',
  password: '',
  role: '',
};

function getApiErrorMessage(error: unknown, fallback: string): string {
  if (axios.isAxiosError(error)) {
    const data = error.response?.data;

    if (Array.isArray(data)) {
      return data
        .map((item: { description?: string; code?: string }) => item.description ?? item.code)
        .filter(Boolean)
        .join(', ');
    }

    if (data && typeof data === 'object') {
      const errors = (data as { errors?: Record<string, string[]> }).errors;
      if (errors) return Object.values(errors).flat().join(' ');

      const title = (data as { title?: string }).title;
      if (title) return title;
    }

    if (error.response?.status === 401) {
      return 'Niet aangemeld of de toegangstoken is ongeldig (401).';
    }

    if (error.response?.status === 403) {
      return 'Je hebt geen toestemming voor deze actie (403).';
    }

    if (!error.response) {
      return 'De API is niet bereikbaar. Controleer de URL, het HTTPS-certificaat en CORS.';
    }
  }

  return error instanceof Error ? error.message : fallback;
}

interface props{
setErrorMessage:(message:string | null) => void;
setSuccessMessage:(message:string | null) => void;
}


const UserCreator = ({setErrorMessage,setSuccessMessage}:props) => {
    const auth = useAuth();
      const accessToken = auth.user?.access_token;
    const [isLoading, setIsLoading] = useState(false);
    async function handleCreateUser(
    values: CreateUserValues,
    helpers: FormikHelpers<CreateUserValues>,
  ) {
    setErrorMessage(null);
    setSuccessMessage(null);

    if (!accessToken) {
      setErrorMessage('Je bent niet aangemeld of er ontbreekt een toegangstoken.');
      return;
    }

    
      

    setIsLoading(true);

    try {
      const response = await axios.post<User>(
        API_BASE_URL,
        {
          name: values.name.trim(),
          email: values.email.trim(),
          password: values.password,
          role: values.role
        },
        {
          headers: {
            Authorization: `Bearer ${accessToken}`,
          },
        },
      );


      helpers.resetForm();
      setSuccessMessage(`Gebruiker ${response.data.userName} is aangemaakt.`);
    } catch (error) {
      setErrorMessage(getApiErrorMessage(error, 'De gebruiker kon niet worden aangemaakt.'));
    } finally {
      setIsLoading(false);
    }
  }
  return (
     <section className="rounded-lg border border-slate-200 bg-white p-6 shadow-sm">
              <h2 className="text-base font-bold text-slate-900">Gebruiker aanmaken</h2>
    
              <Formik initialValues={initialValues} onSubmit={handleCreateUser}>
                {({ isSubmitting }) => (
                  <Form className="mt-4 space-y-4">
                    <div>
                      <label htmlFor="name" className="mb-1 block text-sm font-medium text-slate-700">
                        Naam
                      </label>
                      <Field
                        id="name"
                        name="name"
                        required
                        autoComplete="name"
                        className="w-full rounded-md border border-slate-300 px-3 py-2 text-sm shadow-sm outline-none focus:border-sky-700 focus:ring-2 focus:ring-sky-100"
                        placeholder="Voornaam Achternaam"
                      />
                      <ErrorMessage name="name" component="p" className="mt-1 text-xs text-red-700" />
                    </div>
    
                    <div>
                      <label htmlFor="email" className="mb-1 block text-sm font-medium text-slate-700">
                        E-mailadres
                      </label>
                      <Field
                        id="email"
                        name="email"
                        type="email"
                        required
                        autoComplete="email"
                        className="w-full rounded-md border border-slate-300 px-3 py-2 text-sm shadow-sm outline-none focus:border-sky-700 focus:ring-2 focus:ring-sky-100"
                        placeholder="naam@example.com"
                      />
                      <ErrorMessage name="email" component="p" className="mt-1 text-xs text-red-700" />
                    </div>
    
                    <div>
                      <label htmlFor="password" className="mb-1 block text-sm font-medium text-slate-700">
                        Wachtwoord
                      </label>
                      <Field
                        id="password"
                        name="password"
                        type="password"
                        required
                        autoComplete="new-password"
                        className="w-full rounded-md border border-slate-300 px-3 py-2 text-sm shadow-sm outline-none focus:border-sky-700 focus:ring-2 focus:ring-sky-100"
                        placeholder="Tijdelijk wachtwoord"
                      />
                      <ErrorMessage name="password" component="p" className="mt-1 text-xs text-red-700" />
                    </div>
    
                    <div>
                     <label
  htmlFor="role"
  className="mb-1 block text-sm font-medium text-slate-700"
>
  Rol
</label>

<Field
  as="select"
  id="role"
  name="role"
  required
  className="w-full rounded-md border border-slate-300 bg-white px-3 py-2 text-sm shadow-sm outline-none focus:border-sky-700 focus:ring-2 focus:ring-sky-100"
>
  <option value="">Selecteer een rol</option>
  <option value="Admin">Admin</option>
  <option value="Student">Student</option>
  <option value="Onderzoeker">Onderzoeker</option>
</Field>
                    </div>
    
                    <button
                      type="submit"
                      disabled={isSubmitting || isLoading}
                      className="inline-flex items-center justify-center rounded-md bg-sky-800 px-4 py-2 text-sm font-semibold text-white shadow-sm hover:bg-sky-900 disabled:cursor-not-allowed disabled:opacity-50"
                    >
                      {isSubmitting || isLoading ? 'Gebruiker aanmaken...' : 'Gebruiker aanmaken'}
                    </button>
                  </Form>
                )}
              </Formik>
            </section>
  )
}

export default UserCreator