document.addEventListener('DOMContentLoaded', () => {
  // Controle do menu lateral retrátil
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

 
  const selectStatus = document.getElementById('status-usuario');
  const blocoInativacao = document.getElementById('bloco-inativacao');
  const inputMotivo = document.getElementById('motivo-inativacao');
  const inputPrazo = document.getElementById('prazo-inativacao');

  const atualizarInativacao = () => {
    if (!selectStatus) return;
    const inativo = selectStatus.value === 'inativo';
    if (blocoInativacao) blocoInativacao.hidden = !inativo;
    if (inputMotivo) inputMotivo.required = inativo;
    if (inputPrazo) inputPrazo.required = inativo;
  };

  if (selectStatus) {
    atualizarInativacao(); // aplica o estado correto quando a página volta com erro do servidor
    selectStatus.addEventListener('change', atualizarInativacao);
  }

  // Envio do formulário de cadastro de novo usuário
  // (o POST real é tratado pelo UsuarioController.Criar; aqui só damos feedback no botão)
  const formNovoUsuario = document.getElementById('form-novo-usuario');
  if (formNovoUsuario) {
    formNovoUsuario.addEventListener('submit', () => {
      const botaoCadastrar = formNovoUsuario.querySelector('.botao-cadastrar');
      if (botaoCadastrar) {
        botaoCadastrar.disabled = true;
        botaoCadastrar.textContent = 'Cadastrando...';
      }
    });
  }
});