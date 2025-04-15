CREATE DATABASE vonattarsasag;

USE vonattarsasag;

CREATE TABLE jarat (
    id INT AUTO_INCREMENT PRIMARY KEY,
    from_station VARCHAR(255) NOT NULL,
    to_station VARCHAR(255) NOT NULL,
    day_of_week VARCHAR(20) NOT NULL,
    departure_time TIME NOT NULL,
    arrival_time TIME NOT NULL,
    price DECIMAL(10, 2) NOT NULL,
    type VARCHAR(50) NOT NULL
);

CREATE TABLE felhasznalo (
    id INT AUTO_INCREMENT PRIMARY KEY,
    username VARCHAR(50) NOT NULL,
    email VARCHAR(100) NOT NULL,
    password VARCHAR(100) NOT NULL
);

CREATE TABLE foglalas (
    id INT AUTO_INCREMENT PRIMARY KEY,
    user_id INT NOT NULL,
    jarat_id INT NOT NULL,
    day_of_week VARCHAR(20) NOT NULL,
    departure_time TIME NOT NULL,
    FOREIGN KEY (user_id) REFERENCES felhasznalo(id),
    FOREIGN KEY (jarat_id) REFERENCES jarat(id)
);

INSERT INTO felhasznalo (username, email, password) 
VALUES 
('user1', 'user1@example.com', 'password1'),
('user2', 'user2@example.com', 'password2'),
('user3', 'user3@example.com', 'password3');

INSERT INTO foglalas (user_id, jarat_id, day_of_week, departure_time) 
VALUES 
(2, 1, 'Tuesday', '10:30:00'),
(3, 1, 'Wednesday', '12:15:00'),
(1, 1, 'Friday', '14:45:00');
