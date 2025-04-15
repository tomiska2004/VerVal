import bcrypt from 'bcrypt';
import { getUserIdFromDatabase, createUser, checkAdminStatus } from './db.js';

export const login = async (req, res) => {
  try {
    const { username, password } = req.body;
    const user = await getUserIdFromDatabase(username);

    if (!user || !user.password) {
      return res.redirect('/login?error=Invalid credentials');
    }

    const storedHashedPassword = user.password;
    const isPasswordValid = await bcrypt.compare(String(password), storedHashedPassword);

    if (!isPasswordValid) {
      return res.redirect('/login?error=Invalid credentials');
    }

    const isAdmin = await checkAdminStatus(user.userId);
    req.session.user = { id: user.userId, username, role: isAdmin ? 'admin' : 'user' };
    res.redirect('/');
  } catch (error) {
    console.error('Error during login:', error);
    res.redirect('/login?error=An error occurred');
  }
  return 0;
};

export const register = async (req, res) => {
  const { username, email, password } = req.body;
  const hashedPassword = await bcrypt.hash(password, 10);
  try {
    await createUser({ username, email, password: hashedPassword, role: 'user' });
    res.redirect('/login');
  } catch (error) {
    res.redirect('/register?error=Registration failed');
  }
};

export const logout = (req, res) => {
  req.session.destroy((err) => {
    if (err) {
      return res.status(500).send('Logout error');
    }
    res.redirect('/login');
    return 0;
  });
};

export const authMiddleware = (req, res, next) => {
  if (req.session.user) {
    next();
  } else {
    res.render('login');
  }
};
export const authUltraMiddleware = (req, res, next) => {
  if (req.session.user && req.session.user.role === 'admin') {
    next();
  } else {
    res.render('login');
  }
};
