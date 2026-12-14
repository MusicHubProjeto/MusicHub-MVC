document.addEventListener('DOMContentLoaded', () => {
  // 1. Controle do menu lateral retrátil
  const botaoToggle = document.getElementById('toggle-aside');
  const estadoSalvo = localStorage.getItem('musichub_admin_aside_fechado');

  if (estadoSalvo === 'true') {
    document.body.classList.add('aside-fechado');
  }

  if (botaoToggle) {
    botaoToggle.addEventListener('click', () => {
      const fechado = document.body.classList.toggle('aside-fechado');
      localStorage.setItem('musichub_admin_aside_fechado', fechado);
    });
  }

  // 2. Contador dinâmico de caracteres da biografia
  const campoBiografia = document.getElementById('biografia-artista');
  const contadorBiografia = document.getElementById('contador-biografia');

  const atualizarContador = () => {
    if (!campoBiografia || !contadorBiografia) return;
    const total = campoBiografia.value.length;
    contadorBiografia.textContent = `${total} / 1.000 caracteres`;
  };

  if (campoBiografia) {
    atualizarContador();
    campoBiografia.addEventListener('input', atualizarContador);
  }

  // 3. Pré-visualização ao adicionar foto do artista (validando 5 MB)
  const inputFoto = document.getElementById('input-foto-artista');
  const previewFoto = document.getElementById('preview-foto-artista');
  const placeholderFoto = document.getElementById('placeholder-foto');

  if (inputFoto && previewFoto && placeholderFoto) {
    inputFoto.addEventListener('change', (e) => {
      const ficheiro = e.target.files[0];
      if (!ficheiro) return;

      if (ficheiro.size > 5 * 1024 * 1024) {
        alert('A foto deve ter no máximo 5 MB.');
        inputFoto.value = '';
        return;
      }

      previewFoto.src = URL.createObjectURL(ficheiro);
      previewFoto.classList.remove('oculto');
      placeholderFoto.classList.add('oculto');
    });
  }

  // 4. Exibir/ocultar campos de Motivo e Prazo ao selecionar Status = Inativo
  const selectStatus = document.getElementById('status-artista');
  const blocoInativacao = document.getElementById('bloco-inativacao');
  const inputMotivo = document.getElementById('motivo-inativacao');
  const inputPrazo = document.getElementById('prazo-inativacao');

  if (selectStatus) {
    selectStatus.addEventListener('change', () => {
      const inativo = selectStatus.value === 'inativo';
      if (blocoInativacao) {
        blocoInativacao.style.display = inativo ? 'block' : 'none';
      }
      if (inputMotivo) inputMotivo.required = inativo;
      if (inputPrazo) inputPrazo.required = inativo;
    });
  }

  // 5. Feedback visual no botão ao submeter o formulário ao servidor
  const formNovoArtista = document.getElementById('form-novo-artista');
  if (formNovoArtista) {
    formNovoArtista.addEventListener('submit', () => {
      const btnCadastrar = formNovoArtista.querySelector('.botao-cadastrar');
      if (btnCadastrar) {
        btnCadastrar.disabled = true;
        btnCadastrar.textContent = 'Cadastrando...';
      }
    });
  }
});