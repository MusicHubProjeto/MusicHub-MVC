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

// 2. Contador de caracteres da biografia
const textareaBio = document.getElementById('biografia-artista');
const contadorBio = document.getElementById('contador-bio');

if (textareaBio && contadorBio) {
  textareaBio.addEventListener('input', () => {
    contadorBio.textContent = textareaBio.value.length;
  });
}

// 3. Exibir/ocultar campos de Motivo e Prazo ao trocar o Status do artista
const selectStatus = document.getElementById('status-artista');
const blocoInativacao = document.getElementById('bloco-inativacao');
const textoStatusResumo = document.getElementById('resumo-status-atual');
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
    if (textoStatusResumo) {
      textoStatusResumo.textContent = inativo ? 'Inativo' : 'Ativo';
    }
  });
}

// 4. Confirmação ao excluir artista permanentemente
const formExcluirArtista = document.getElementById('form-excluir-artista');
if (formExcluirArtista) {
  formExcluirArtista.addEventListener('submit', (e) => {
    const confirmar = confirm('Tem certeza que deseja excluir este artista permanentemente? Esta ação não pode ser desfeita.');
    if (!confirmar) {
      e.preventDefault();
    }
  });
}

// 5. Feedback visual ao salvar alterações
const formEditarArtista = document.getElementById('form-editar-artista');
if (formEditarArtista) {
  formEditarArtista.addEventListener('submit', () => {
    const btnSalvar = formEditarArtista.querySelector('.botao-salvar');
    if (btnSalvar) {
      btnSalvar.disabled = true;
      btnSalvar.textContent = 'Salvando...';
    }
  });
}