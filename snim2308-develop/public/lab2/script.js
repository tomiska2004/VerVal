let playerName;
let playerMoney;
let playerCurrency;
let isAllowed = true;
let sum;

function updatePlayerInfo() {
  const infoDiv = document.getElementById('player-info');
  infoDiv.style.display = 'block';

  // Toroljuk a gyerekeekt
  while (infoDiv.firstChild) {
    infoDiv.removeChild(infoDiv.firstChild);
  }

  const playerNameText = document.createTextNode(`Játékos: ${playerName}`);

  const playerNameParagraph = document.createElement('p');

  playerNameParagraph.appendChild(playerNameText);

  infoDiv.appendChild(playerNameParagraph);

  const playerMoneyText = document.createTextNode(`Pénz: ${playerMoney.toFixed(2)} ${playerCurrency}`);

  const playerMoneyParagraph = document.createElement('p');

  playerMoneyParagraph.appendChild(playerMoneyText);

  infoDiv.appendChild(playerMoneyParagraph);
}
function startGame() {
  const form = document.getElementById('user-form');
  playerName = form.nickname.value;
  playerCurrency = form.currency.value;
  switch (playerCurrency) {
    case 'HUF':
      sum = 1000;
      break;
    case 'EUR':
      sum = 5;
      break;
    case 'USD':
      sum = 3.5;
      break;
    default:
      sum = 0; // Alap
      break;
  }
  playerMoney = parseFloat(form.money.value);
  playerCurrency = form.currency.value;

  if (playerMoney <= 0) {
    alert('Kérlek adj meg egy érvényes pénzösszeget!');
    return;
  }
  const hiddenForm = document.getElementById('user-form');
  hiddenForm.style.display = 'none';

  updatePlayerInfo();
  const hiddenElements = document.getElementsByClassName('hidden');
  for (let i = 0; i < hiddenElements.length; i++) {
    hiddenElements[i].style.display = 'block';
  }
}

function stopGame() {
  document.getElementById('stop-button').style.display = 'none';
  isAllowed = false;
  const hiddenElements = document.getElementsByClassName('hidden');
  for (let i = 0; i < hiddenElements.length; i++) {
    hiddenElements[i].style.display = 'none';
  }
  const hiddenForm = document.getElementById('user-form');
  hiddenForm.style.display = 'block';
}

function evaluateGuess(guess) {
  if (isAllowed) {
    const correctGuess = Math.floor(Math.random() * 3) + 1;
    if (guess === correctGuess) {
      playerMoney += sum;
      alert('Gratulálunk, eltaláltad!');
    } else {
      playerMoney -= 2 * sum;
      alert('Sajnos nem találtad el.');
    }
    updatePlayerInfo();

    if (guess === 1) {
      const newImage = guess === correctGuess ? 'red.jpg' : 'blue.jpg';
      document.getElementById('black-image1').src = newImage;
    }
    if (guess === 2) {
      const newImage = guess === correctGuess ? 'red.jpg' : 'blue.jpg';
      document.getElementById('black-image2').src = newImage;
    }
    if (guess === 3) {
      const newImage = guess === correctGuess ? 'red.jpg' : 'blue.jpg';
      document.getElementById('black-image3').src = newImage;
    }
    isAllowed = false;
  }
}

function goGame() {
  const newImage = 'black.jpg';
  document.getElementById('black-image1').src = newImage;
  document.getElementById('black-image2').src = newImage;
  document.getElementById('black-image3').src = newImage;
  if (playerMoney < 2 * sum) {
    alert('Nincs elég pénzed!');
    isAllowed = false;
  } else {
    isAllowed = true;
  }
}
document.getElementById('go-button').addEventListener('click', () => {
  goGame();
});
document.getElementById('user-form').addEventListener('submit', (event) => {
  event.preventDefault(); // ha ez nincs ott akkor ujratolti magat
  startGame();
});
document.getElementById('stop-button').addEventListener('click', () => {
  stopGame();
});

document.getElementById('black-image1').addEventListener('click', () => {
  evaluateGuess(1);
});

document.getElementById('black-image2').addEventListener('click', () => {
  evaluateGuess(2);
});

document.getElementById('black-image3').addEventListener('click', () => {
  evaluateGuess(3);
});
