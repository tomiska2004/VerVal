import mysql from 'mysql2';

const pool = mysql.createPool({
  connectionLimit: 10,
  database: 'vonattarsasag',
  host: 'localhost',
  port: 3306,
  user: 'root',
  password: 'PingP@ng12',
});

export function addTrainRouteToDatabase(route) {
  const sql = `
     INSERT INTO jarat (from_station, to_station, day_of_week, departure_time, arrival_time, price, type)
      VALUES (?, ?, ?, ?, ?, ?, ?)
     `;
  const values = [
    route.from,
    route.to,
    route.dayOfWeek,
    route.departureTime,
    route.arrivalTime,
    route.price,
    route.type,
  ];
  return pool.query(sql, values);
}
export function addTrainIntermediateRouteToDatabase(route) {
  const sql = `
      INSERT INTO koztes_allomas (jarat_id, station_name, station_order, price, time)
      VALUES (?, ?, ?, ?, ?);
    `;
  const values = [route.jaratId, route.koztesAllomas, route.order, route.ar, route.erkezesiIdo];
  return pool.query(sql, values);
}

export function getTrainRoutes() {
  return new Promise((resolve) => {
    const sql = 'SELECT * FROM jarat';
    pool.query(sql, (queryErr, result) => {
      resolve(result);
    });
  });
}

export function getFoglalasok(jaratId) {
  return new Promise((resolve) => {
    pool.query('SELECT * FROM foglalas WHERE jarat_id = ?', [jaratId], (error, results) => {
      resolve(results);
    });
  });
}
export function getFoglalasById(id) {
  return new Promise((resolve) => {
    pool.query('SELECT * FROM foglalas WHERE id = ?', [id], (error, results) => {
      resolve(results);
    });
  });
}
export function getFelhasznalok() {
  return new Promise((resolve) => {
    pool.query('SELECT * FROM felhasznalo', (queryErr, results) => {
      resolve(results);
    });
  });
}

export function addReservationToDatabase(reservation) {
  return new Promise((resolve) => {
    const sql = `
      INSERT INTO foglalas (user_id, jarat_id, day_of_week, departure_time, week)
      VALUES (?, ?, ?, ?, ?)
    `;
    const values = [
      reservation.userId,
      reservation.jaratId,
      reservation.dayOfWeek,
      reservation.departureTime,
      reservation.week,
    ];

    pool.query(sql, values, (queryErr, results) => {
      resolve(results);
    });
  });
}

export function getJaratok(from, to, minPrice, maxPrice) {
  return new Promise((resolve) => {
    const query = `
     SELECT 
        j1.from_station AS from_station, j1.to_station AS to_station,
        j1.id AS id,
        j1.departure_time AS departure_time,
        j1.arrival_time AS arrival_time,
        j1.price AS price
    FROM 
        jarat j1
    WHERE 
        j1.from_station = ? AND j1.to_station = ? AND j1.price BETWEEN ? AND ?
    UNION
    SELECT 
        j1.from_station AS from_station, j2.to_station AS to_station,
        j1.id * 100 + j2.id AS id,
        j1.departure_time AS departure_time,
        j2.arrival_time AS arrival_time,
        (j1.price + j2.price) AS price
    FROM 
        jarat j1
    JOIN 
        jarat j2 ON j1.to_station = j2.from_station
    WHERE 
        j1.from_station = ? AND j2.to_station = ? AND j1.price + j2.price BETWEEN ? AND ?
        AND j1.id != j2.id -- avoid circular routes
    ORDER BY 
        arrival_time`;
    pool.query(query, [from, to, minPrice, maxPrice, from, to, minPrice, maxPrice], (error, results) => {
      resolve(results);
    });
  });
}

export function getTrainRoutesOne(jaratId) {
  return new Promise((resolve) => {
    pool.query('SELECT day_of_week, departure_time FROM jarat WHERE id = ?', [jaratId], (queryErr, result) => {
      resolve(result);
    });
  });
}

export function getAllJaratIdsFromDatabase() {
  return new Promise((resolve) => {
    pool.query('SELECT id FROM jarat', (error, results) => {
      const jaratIds = results.map((result) => result.id);
      resolve(jaratIds);
    });
  });
}
function getAllFoglalasIdsFromDatabase() {
  return new Promise((resolve) => {
    pool.query('SELECT id FROM foglalas', (error, results) => {
      const jaratIds = results.map((result) => result.id);
      resolve(jaratIds);
    });
  });
}
export async function checkValidJaratIds(jaratIds) {
  try {
    const validJaratIds = [];
    const allJaratIds = await getAllJaratIdsFromDatabase();

    jaratIds.forEach((jaratId) => {
      if (allJaratIds.includes(jaratId)) {
        validJaratIds.push(jaratId);
      }
    });

    return validJaratIds;
  } catch (error) {
    console.error('Error checking valid jaratIds:', error);
    throw error;
  }
}
export async function checkValidFoglalasIds(foglalasIds) {
  try {
    const validFoglalasIds = [];
    const allFoglalasIds = await getAllFoglalasIdsFromDatabase();

    foglalasIds.forEach((foglalasId) => {
      if (allFoglalasIds.includes(foglalasId)) {
        validFoglalasIds.push(foglalasId);
      }
    });

    return validFoglalasIds;
  } catch (error) {
    console.error('Error checking valid foglalasIds:', error);
    throw error;
  }
}

function getAllUserIdsFromDatabase() {
  return new Promise((resolve) => {
    pool.query('SELECT id FROM felhasznalo', (error, results) => {
      const jaratIds = results.map((result) => result.id);
      resolve(jaratIds);
    });
  });
}
export function getUserIdFromDatabase(username) {
  return new Promise((resolve) => {
    pool.query('SELECT id, password FROM felhasznalo WHERE username = ?', [username], (error, results) => {
      const userId = results.length > 0 ? results[0].id : null;
      const password = results.length > 0 ? results[0].password : null;
      resolve({ userId, password });
    });
  });
}
export async function checkValidJUserIds(UserIds) {
  try {
    const validUserIds = [];
    const allUserIds = await getAllUserIdsFromDatabase();

    UserIds.forEach((UserId) => {
      if (allUserIds.includes(UserId)) {
        validUserIds.push(UserId);
      }
    });

    return validUserIds;
  } catch (error) {
    console.error('Error checking valid jaratIds:', error);
    throw error;
  }
}
export function getTrainRouteDetails(jaratId) {
  return new Promise((resolve) => {
    const sql = 'SELECT price, type FROM jarat WHERE id = ?';
    pool.query(sql, [jaratId], (queryErr, result) => {
      resolve(result[0]);
      return 1;
    });
  });
}
export function deleteFoglalasFromDatabase(foglalasId) {
  return new Promise((resolve) => {
    const sql = 'DELETE FROM foglalas WHERE id = ?';
    pool.query(sql, [foglalasId], () => {
      resolve();
    });
  });
}

export const createUser = ({ username, email, password, role }) => {
  try {
    pool.query('INSERT INTO felhasznalo (username, email, password, role) VALUES (?, ?, ?, ?)', [
      username,
      email,
      password,
      role,
    ]);
    return 0;
  } catch (err) {
    console.error('Error creating user:', err);
    throw err;
  }
};
export function checkAdminStatus(userId) {
  return new Promise((resolve) => {
    const query = 'SELECT role FROM felhasznalo WHERE id = ?';
    pool.query(query, [userId], (error, result) => {
      if (result.length === 0) {
        return resolve(false); // Ha nincs ilyen felhasználó, false
      }
      const userRole = result[0].role;
      resolve(userRole === 'admin'); // True, ha admin, különben false
      return 0;
    });
  });
}
export function deleteFoglalass(jaratId) {
  return new Promise((resolve) => {
    const sql = 'DELETE FROM foglalas WHERE jarat_id = ?';
    pool.query(sql, [jaratId], () => {
      resolve();
    });
  });
}
export function deleteJaratt(jaratId) {
  return new Promise((resolve) => {
    const sql = 'DELETE FROM jarat WHERE id = ?';
    pool.query(sql, [jaratId], () => {
      resolve();
    });
  });
}
