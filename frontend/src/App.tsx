import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom';
import { Layout } from './components/Layout';
import Clientes from './pages/Clientes';
import Departamentos from './pages/Departamentos';
import Fornecedores from './pages/Fornecedores';
import Funcionarios from './pages/Funcionarios';
import Inicio from './pages/Inicio';
import Login from './pages/Login';
import Menu from './pages/Menu';
import Produtos from './pages/Produtos';
import Vendas from './pages/Vendas';

export default function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/login" element={<Login />} />
        <Route element={<Layout />}>
          <Route path="/" element={<Inicio />} />
          <Route path="/vendas" element={<Vendas />} />
          <Route path="/clientes" element={<Clientes />} />
          <Route path="/produtos" element={<Produtos />} />
          <Route path="/fornecedores" element={<Fornecedores />} />
          <Route path="/funcionarios" element={<Funcionarios />} />
          <Route path="/departamentos" element={<Departamentos />} />
          <Route path="/menu" element={<Menu />} />
        </Route>
        <Route path="*" element={<Navigate to="/" replace />} />
      </Routes>
    </BrowserRouter>
  );
}
