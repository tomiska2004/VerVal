// eslint-disable-next-line max-lines-per-function
document.addEventListener('DOMContentLoaded', () => {
  const jaratokLista = document.getElementById('jaratok-lista');
  let lastExtraInfoRow = null; // Utolsó megjelenített extra információs sor

  if (jaratokLista) {
    jaratokLista.addEventListener('click', async (event) => {
      const tr = event.target.closest('tr');
      if (!tr || !tr.dataset.jaratid) return;

      const jaratId = tr.dataset.jaratid;

      // Ha a kattintott gomb "Törlés" gomb
      if (event.target.classList.contains('torles-btn2')) {
        try {
          const res = await fetch(`/jaratok/torles/${jaratId}`, {
            method: 'DELETE',
          });

          if (!res.ok) {
            throw new Error('Hiba történt a járat törlésekor');
          }

          // Sikeres törlés esetén távolítsuk el a sort
          tr.remove();
        } catch (error) {
          console.error('Hiba történt a járat törlésekor:', error);
        }
      } else {
        // Ha nem "Törlés" gombra kattintottak, lekérdezzük a kiválasztott járat részleteit
        try {
          const res = await fetch(`/jaratok/reszletek/${jaratId}`);
          if (!res.ok) {
            throw new Error('Hiba történt a részletek lekérdezésekor');
          }
          const data = await res.json();

          // Törölje az utolsó megjelenített extra információs sort, ha van ilyen
          if (lastExtraInfoRow) {
            lastExtraInfoRow.remove();
          }

          // uj
          const extraInfoRow = document.createElement('tr');
          extraInfoRow.classList.add('extra-info-row');

          const extraInfoCell = document.createElement('td');
          extraInfoCell.colSpan = '4'; // Az összes oszlopot átfogja

          // +info
          extraInfoCell.textContent = `Ár: ${data.price}, Típus: ${data.type}`;
          extraInfoRow.appendChild(extraInfoCell);
          tr.parentNode.insertBefore(extraInfoRow, tr.nextSibling);
          lastExtraInfoRow = extraInfoRow;
        } catch (error) {
          console.error('Hiba történt a részletek lekérdezésekor:', error);
        }
      }
    });
  }

  const foglalasokLista = document.getElementById('foglalasok-lista');

  foglalasokLista.addEventListener('click', async (event) => {
    if (event.target.classList.contains('torles-btn')) {
      const foglalasId = event.target.dataset.foglalasid;

      try {
        const res = await fetch(`/foglalasok/torles/${foglalasId}`, {
          method: 'DELETE',
        });
        if (!res.ok) {
          throw new Error('Hiba történt a foglalás törlésekor');
        }
        const li = event.target.closest('li');
        li.remove();
      } catch (error) {
        console.error('Error:', error);
      }
    }
  });
});
