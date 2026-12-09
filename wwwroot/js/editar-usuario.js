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

// 2. Exibir/ocultar campos de Motivo e Prazo ao trocar o Status da conta
const selectStatus = document.getElementById('status-usuario');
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

// 3. Feedback ao clicar em "Enviar redefinição" de senha
const btnRedefinirSenha = document.getElementById('btn-enviar-redefinicao');
if (btnRedefinirSenha) {
  btnRedefinirSenha.addEventListener('click', () => {
    const textoOriginal = btnRedefinirSenha.textContent;
    btnRedefinirSenha.disabled = true;
    btnRedefinirSenha.textContent = 'Link enviado!';
    setTimeout(() => {
      btnRedefinirSenha.disabled = false;
      btnRedefinirSenha.textContent = textoOriginal;
    }, 3000);
  });
}

// 4. Confirmação ao excluir conta permanentemente
const formExcluirUsuario = document.getElementById('form-excluir-usuario');
if (formExcluirUsuario) {
  formExcluirUsuario.addEventListener('submit', (e) => {
    const confirmar = confirm('Tem certeza que deseja excluir esta conta permanentemente? Esta ação não pode ser desfeita.');
    if (!confirmar) {
      e.preventDefault();
    }
  });
}

// 5. Feedback visual ao salvar alterações
const formEditarUsuario = document.getElementById('form-editar-usuario');
if (formEditarUsuario) {
  formEditarUsuario.addEventListener('submit', () => {
    const btnSalvar = formEditarUsuario.querySelector('.botao-salvar');
    if (btnSalvar) {
      btnSalvar.disabled = true;
      btnSalvar.textContent = 'Salvando...';
    }
  });
}