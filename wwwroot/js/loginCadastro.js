const palco = document.getElementById('palco');

const paineis = {
  login: document.getElementById('login'),
  cadastro: document.getElementById('cadastro'),
};

// Lê o # do endereço: /Account#cadastro abre o cadastro, qualquer outro abre o login
function alvoDoEndereco() {
  if (location.hash === '#cadastro') return 'cadastro';
  if (location.hash === '#login') return 'login';
  return palco.dataset.painel === 'cadastro' ? 'cadastro' : 'login';
}

function mostrar(alvo, animar = true) {
  // Sem animação na primeira carga, para não "deslizar" ao abrir a página
  if (!animar) palco.style.transition = 'none';

  palco.classList.toggle('no-cadastro', alvo === 'cadastro');

  // O painel que está fora da tela fica "inert":
  // não recebe foco do Tab e não é lido por leitor de tela
  for (const [nome, painel] of Object.entries(paineis)) {
    painel.inert = nome !== alvo;
  }

  // Título da aba
  document.title = alvo === 'cadastro' ? 'Cadastro - MusicHub' : 'Login - MusicHub';

  if (!animar) {
    palco.offsetWidth; // força o navegador a aplicar o estado antes de religar a animação
    palco.style.transition = '';
  }
}

// Links "Cadastre-se" e "Entrar"
document.querySelectorAll('[data-alvo]').forEach((link) => {
  link.addEventListener('click', (e) => {
    e.preventDefault();
    const alvo = link.dataset.alvo;
    history.pushState(null, '', '#' + alvo); // o botão "voltar" do navegador também funciona
    mostrar(alvo);
  });
});

// Botão voltar/avançar do navegador
window.addEventListener('popstate', () => mostrar(alvoDoEndereco()));

// Estado inicial
mostrar(alvoDoEndereco(), false);

