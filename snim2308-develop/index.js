import express from 'express';
import path from 'path';
import session from 'express-session';
import routes from './routes.js';

const app = express();
app.set('view engine', 'ejs');
app.set('views', path.join(process.cwd(), 'views'));
app.use(express.urlencoded({ extended: true }));
app.use(express.json());
app.use(
  session({
    secret: 'secret-key',
    resave: false,
    saveUninitialized: true,
  }),
);
app.use((req, res, next) => {
  res.locals.currentUser = req.session.user;
  next();
});
app.use('/', routes);
app.use(express.static(path.join(process.cwd(), 'public')));

const port = 8080;

app.listen(port, () => {
  console.log(`Szerver fut a ${port} porton.`);
});
