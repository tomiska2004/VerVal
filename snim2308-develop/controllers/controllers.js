import {
  addTrainRouteToDatabase,
  getTrainRoutes,
  getFoglalasok,
  getFelhasznalok,
  addReservationToDatabase,
  getJaratok,
  getTrainRoutesOne,
  checkValidJaratIds,
  checkValidJUserIds,
  getTrainRouteDetails,
  deleteFoglalasFromDatabase,
  checkValidFoglalasIds,
  getFoglalasById,
  addTrainIntermediateRouteToDatabase,
  getAllJaratIdsFromDatabase,
  checkAdminStatus,
  deleteFoglalass,
  deleteJaratt,
} from './db.js';

const allowedTrainTypes = ['Személyvonat', 'Gyorsvonat', 'IC', 'EC'];
function checkRequiredFields(fields) {
  const { from, to, dayOfWeek, departureTime, arrivalTime, price, type } = fields;
  if (!from || !to || !dayOfWeek || !departureTime || !arrivalTime || !price || !type) {
    return 'Minden mezőt ki kell tölteni.';
  }
  return null;
}
function validateFields(fields) {
  const { price, dayOfWeek, type } = fields;
  const parsedPrice = parseFloat(price);
  if (Number.isNaN(parsedPrice) || (parsedPrice <= 0 && !allowedTrainTypes.includes(type))) {
    return 'Az árnak pozitív számnak kell lennie.';
  }
  const validDaysOfWeek = ['Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday', 'Sunday'];
  if (!validDaysOfWeek.includes(dayOfWeek)) {
    return 'A nap érvénytelen formátumú.';
  }
  return null;
}
function checkValidPrice(minPrice, maxPrice) {
  const parsedMinPrice = parseFloat(minPrice);
  const parsedMaxPrice = parseFloat(maxPrice);
  if (
    Number.isNaN(parsedMinPrice) ||
    Number.isNaN(parsedMaxPrice) ||
    parsedMinPrice < 0 ||
    parsedMaxPrice < 0 ||
    parsedMaxPrice <= parsedMinPrice
  )
    return 'Hiba';
  return null;
}

export function addTrainRoute(req, res) {
  const { from, to, dayOfWeek, departureTime, arrivalTime, price, type } = req.body;
  const requiredFieldsError = checkRequiredFields(req.body);
  if (requiredFieldsError) {
    return res.status(400).send(requiredFieldsError);
  }

  const validationError = validateFields(req.body);
  if (validationError) {
    return res.status(400).send(validationError);
  }
  const parsedPrice = parseFloat(price);
  const { role } = req.session.user;
  if (role !== 'admin') {
    res.redirect('/');
  }
  const uniqueID = Date.now();

  const newTrainRoute = {
    id: uniqueID,
    from,
    to,
    dayOfWeek,
    departureTime,
    arrivalTime,
    price: parsedPrice,
    type,
  };

  addTrainRouteToDatabase(newTrainRoute);

  res.redirect('/');
  return uniqueID;
}

export async function addTrainIntermediateRoute(req, res) {
  const { jaratId, koztesAllomas, erkezesiIdo, ar, order } = req.body;

  if (!jaratId || !koztesAllomas || !erkezesiIdo || !ar || !order) {
    return res.status(400).send('Minden mezőt ki kell tölteni.');
  }

  const parsedPrice = parseFloat(ar);
  if (Number.isNaN(parsedPrice) || parsedPrice <= 0) {
    return res.status(400).send('Az árnak pozitív számnak kell lennie.');
  }
  const validJaratIds = await checkValidJaratIds([parseInt(jaratId, 10)]);
  if (!validJaratIds.length) {
    res.redirect('/index');
  }
  const newTrainRoute = {
    id: [parseInt(jaratId, 10)],
    koztesAllomas,
    erkezesiIdo,
    ar: parsedPrice,
    order: [parseInt(order, 10)],
  };
  addTrainIntermediateRouteToDatabase(newTrainRoute);

  res.redirect('/');
  return jaratId;
}

export async function listTrainRoutes() {
  try {
    const trainRoutes = await getTrainRoutes();
    return trainRoutes;
  } catch (error) {
    console.error('Error fetching train routes:', error);
    throw error;
  }
}
export async function listFoglalasok(req, res) {
  try {
    const { jaratId } = req.query;
    let validJaratIds;
    if (jaratId < 1000) {
      validJaratIds = await checkValidJaratIds([parseInt(jaratId, 10)]);
      const foglalasokk = await getFoglalasok(jaratId);
      const felhasznalokk = await getFelhasznalok();
      const errorMessage = '';
      res.render('foglalasok', { foglalasokk, felhasznalokk, jaratId, errorMessage });
    } else {
      const lastTwoDigits = jaratId % 100; // Utolsó két számjegy
      const firstTwoDigits = Math.floor(jaratId / 100); // Első két számjegy
      if (lastTwoDigits !== firstTwoDigits) {
        // Különböző járatokat választunk
        validJaratIds = await checkValidJaratIds([parseInt(lastTwoDigits, 10)]);
        const foglalasokk = await getFoglalasok(String(lastTwoDigits));
        const felhasznalokk = await getFelhasznalok();
        const errorMessage = '';
        res.render('foglalasok', { foglalasokk, felhasznalokk, jaratId, errorMessage });
      } else {
        console.log('Az első két és az utolsó két számjegy azonos, különböző járatokat válassz ki.');
      }
    }
    if (!validJaratIds.length) {
      res.redirect('/');
    }
  } catch (error) {
    console.error('Error fetching foglalasok:', error);
    res.status(500).send('Internal Server Error');
  }
  return 0;
}

async function validateReservationInput(userId, jaratId, week) {
  const validUserIds = await checkValidJUserIds([parseInt(userId, 10)]);
  if (!validUserIds.length) {
    return 'Érvénytelen felhasználói azonosító.';
  }

  if (week < 1 || week > 52) {
    return 'A hét értékének 1 és 52 között kell lennie.';
  }

  let validJaratIds;
  if (jaratId < 1000) {
    validJaratIds = await checkValidJaratIds([parseInt(jaratId, 10)]);
  } else {
    const lastTwoDigits = jaratId % 100;
    const firstTwoDigits = Math.floor(jaratId / 100);
    validJaratIds = await checkValidJaratIds([parseInt(lastTwoDigits, 10)]);
    if (!validJaratIds.length) {
      return 'Érvénytelen járat azonosító.';
    }
    validJaratIds = await checkValidJaratIds([parseInt(firstTwoDigits, 10)]);
  }

  if (!validJaratIds.length) {
    return 'Érvénytelen járat azonosító.';
  }

  return null;
}
async function addReservation(userId, jaratId, week, firstTrainRoute) {
  const reservation = {
    userId,
    jaratId,
    dayOfWeek: firstTrainRoute.day_of_week,
    departureTime: firstTrainRoute.departure_time,
    week,
  };

  await addReservationToDatabase(reservation);
}
export async function reserveTrain(req, res) {
  try {
    const { jaratId, week } = req.body;
    const userId = req.session.user.id;

    const errorMessage = await validateReservationInput(userId, jaratId, week);
    if (errorMessage) {
      return res.render('foglalasok', { errorMessage });
    }

    if (jaratId < 1000) {
      const trainRoutes = await getTrainRoutesOne(jaratId);
      const firstTrainRoute = trainRoutes[0];

      await addReservation(userId, jaratId, week, firstTrainRoute);

      const foglalasokk = await getFoglalasok(jaratId);
      const felhasznalokk = await getFelhasznalok();
      res.render('foglalasok', { foglalasokk, felhasznalokk, jaratId, errorMessage: 'Foglalás sikeres!' });
    } else {
      const lastTwoDigits = jaratId % 100;
      const firstTwoDigits = Math.floor(jaratId / 100);

      const trainRoutes1 = await getTrainRoutesOne(lastTwoDigits);
      if (!trainRoutes1 || trainRoutes1.length === 0) {
        return res.render('foglalasok', { errorMessage: 'Foglalás sikeres!' });
      }
      const firstTrainRoute1 = trainRoutes1[0];
      if (!firstTrainRoute1.day_of_week || !firstTrainRoute1.departure_time) {
        return res.render('foglalasok', { error: 'Hiányzó adatok a vonatútban.', errorMessage: '' });
      }
      await addReservation(userId, lastTwoDigits, week, firstTrainRoute1);

      const trainRoutes2 = await getTrainRoutesOne(firstTwoDigits);
      if (!trainRoutes2 || trainRoutes2.length === 0) {
        return res.render('foglalasok', { errorMessage: 'Foglalás sikeres!' });
      }
      const firstTrainRoute2 = trainRoutes2[0];
      if (!firstTrainRoute2.day_of_week || !firstTrainRoute2.departure_time) {
        return res.render('foglalasok', { error: 'Hiányzó adatok a vonatútban.', errorMessage: '' });
      }
      await addReservation(userId, firstTwoDigits, week, firstTrainRoute2);

      const foglalasokk = await getFoglalasok(lastTwoDigits);
      const felhasznalokk = await getFelhasznalok();
      res.render('foglalasok', { foglalasokk, felhasznalokk, jaratId, errorMessage: 'Foglalás sikeres!' });
    }
  } catch (error) {
    console.error('Hiba a foglalás létrehozása közben:', error);
    res.render('foglalasok', { errorMessage: 'Hiba történt a foglalás létrehozása közben.' });
  }
  return 0;
}

export async function searchJaratok(req, res) {
  try {
    const { from, to, minPrice, maxPrice } = req.query;
    if (!from || !to || !minPrice || !maxPrice) {
      return 'Minden mezőt ki kell tölteni.';
    }
    const requiredFieldsError = checkValidPrice(minPrice, maxPrice);
    if (requiredFieldsError) {
      return res.status(400).send(requiredFieldsError);
    }
    const jaratok = await getJaratok(from, to, minPrice, maxPrice);
    const user = req.session;
    res.render('jarat', { jaratok, user });
  } catch (error) {
    console.error('Error fetching jaratok:', error);
    res.status(500).send('Internal Server Error');
  }
  return 0;
}

export function form(res) {
  res.render('index');
}

export async function renderTrainRoutes(req, res) {
  try {
    const { user } = req.session;
    const jaratok = await listTrainRoutes();
    res.render('jarat', { jaratok, user });
  } catch (error) {
    console.error('Error fetching train routes:', error);
    res.status(500).send('Internal Server Error');
  }
}

export async function renderIndex(req, res) {
  try {
    const jaratIds = await getAllJaratIdsFromDatabase();
    const { userID } = req.session;
    if (!checkAdminStatus(userID)) {
      res.render('/');
    }
    res.render('index', { jaratIds });
  } catch (error) {
    console.error('Error fetching train routes:', error);
    res.status(500).send('Internal Server Error');
  }
}
export async function getTrainRouteDetailsById(req, res) {
  try {
    const { jaratId } = req.params;
    let validJaratIds;
    if (jaratId < 1000) {
      validJaratIds = await checkValidJaratIds([parseInt(jaratId, 10)]);
    } else {
      const lastTwoDigits = jaratId % 100; // Utolsó két számjegy
      const firstTwoDigits = Math.floor(jaratId / 100); // Első két számjegy
      validJaratIds = await checkValidJaratIds([firstTwoDigits, lastTwoDigits]);
    }
    if (!validJaratIds.length) {
      res.redirect('/');
    }
    const details = await getTrainRouteDetails(jaratId);
    if (!details) {
      return res.status(404).send({ error: 'Járat nem található' });
    }
    res.json(details);
  } catch (error) {
    console.error('Error fetching train route details:', error);
    res.status(500).send({ error: 'Internal Server Error' });
  }
  return 1;
}
export async function deleteFoglalas(req, res) {
  const { id } = req.params;
  const validFoglalasIds = await checkValidFoglalasIds([parseInt(id, 10)]);

  if (!validFoglalasIds.length) {
    return res.redirect('/');
  }

  try {
    const foglalas = await getFoglalasById(id);
    if (!foglalas) {
      return res.redirect('/');
    }
    if (req.session.user.userId !== foglalas.user_id) {
      return res.status(403).send('Nincs jogosultságod törölni ezt a foglalást.');
    }

    await deleteFoglalasFromDatabase(id);
    res.status(200).send('A foglalás sikeresen törölve.');
  } catch (error) {
    console.error('Hiba történt a foglalás törlése közben:', error);
    res.status(500).send('Belső szerverhiba');
  }
  return 0;
}

export async function deleteJarat(req, res) {
  const { id } = req.params;
  try {
    // Először töröljük az összes hozzá tartozó foglalást
    const { userID } = req.session;
    if (!checkAdminStatus(userID)) {
      res.render('/');
    }
    const validJaratIds = await checkValidJaratIds([parseInt(id, 10)]);
    if (!validJaratIds) {
      res.render('/');
    }
    await deleteFoglalass(id);

    // Majd töröljük magát a járatot
    const deletedJarat = await deleteJaratt(id);
    if (deletedJarat) {
      res.status(200).send();
    } else {
      res.status(404).json({ error: 'Nem található járat ezzel az azonosítóval' });
    }
  } catch (error) {
    console.error('Hiba történt a járat törlése közben:', error);
    res.status(500).json({ error: 'Szerver hiba a törlés során' });
  }
}
