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

// 2. Exibir duração formatada (mm:ss) ao digitar os segundos
const inputDuracao = document.getElementById('duracao-musica');
const textoDuracao = document.getElementById('duracao-formatada');

function atualizarDuracaoFormatada() {
  if (!inputDuracao || !textoDuracao) return;
  const totalSegundos = parseInt(inputDuracao.value, 10);
  if (isNaN(totalSegundos) || totalSegundos <= 0) {
    textoDuracao.textContent = '';
    return;
  }
  const minutos = Math.floor(totalSegundos / 60);
  const segundos = String(totalSegundos % 60).padStart(2, '0');
  textoDuracao.textContent = `Equivale a ${minutos}:${segundos}`;
}

if (inputDuracao) {
  atualizarDuracaoFormatada();
  inputDuracao.addEventListener('input', atualizarDuracaoFormatada);
}

// 3. Exibir/ocultar campos de Motivo e Prazo ao trocar o Status da música
const selectStatus = document.getElementById('status-musica');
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

// 4. Confirmação ao excluir música permanentemente
const formExcluirMusica = document.getElementById('form-excluir-musica');
if (formExcluirMusica) {
  formExcluirMusica.addEventListener('submit', (e) => {
    const confirmar = confirm('Tem certeza que deseja excluir esta música permanentemente? Esta ação não pode ser desfeita.');
    if (!confirmar) {
      e.preventDefault();
    }
  });
}

// 5. Feedback visual ao salvar alterações
const formEditarMusica = document.getElementById('form-editar-musica');
if (formEditarMusica) {
  formEditarMusica.addEventListener('submit', () => {
    const btnSalvar = formEditarMusica.querySelector('.botao-salvar');
    if (btnSalvar) {
      btnSalvar.disabled = true;
      btnSalvar.textContent = 'Salvando...';
    }
  });
}