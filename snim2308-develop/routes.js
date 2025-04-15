import express from 'express';
import * as controllers from './controllers/controllers.js';
import { login, logout, register, authMiddleware, authUltraMiddleware } from './controllers/auth.js';

const router = express.Router();

router.get('/', controllers.renderTrainRoutes);
router.get('/foglalasok', authMiddleware, controllers.listFoglalasok);
router.post('/submit_form', authUltraMiddleware, controllers.addTrainRoute);
router.post('/foglalas_form', authMiddleware, controllers.reserveTrain);
router.get('/jaratok', controllers.searchJaratok);
router.get('/jaratok/reszletek/:jaratId', controllers.getTrainRouteDetailsById);
router.delete('/foglalasok/torles/:id', authMiddleware, controllers.deleteFoglalas);
router.get('/index', authUltraMiddleware, controllers.renderIndex);
router.post('/login', login);
router.post('/register', register);
router.post('/logout', logout);
router.post('/submit_intermediate_form', authMiddleware, controllers.addTrainIntermediateRoute);
router.delete('/jaratok/torles/:id', authUltraMiddleware, controllers.deleteJarat);
router.get('/register', (req, res) => {
  res.render('register');
});
router.get('/login', (req, res) => {
  const { error } = req.query;
  res.render('login', { error });
});

export default router;
