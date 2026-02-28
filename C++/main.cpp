#include <iostream>
#include <fstream>
#include <sstream>
#include <string>



void edit_questions() {
    std::ofstream qout("questions.txt");
    std::cout << "Enter 10 questions\n";
    for (int i = 0; i < 10; ++i) {
        std::string question;
        std::cout << i + 1 << ": ";
        std::getline(std::cin, question);
        qout << question << "\n";
    }
    qout.close();
    std::cout << "Questions updated .\n";
}
   
void edit_answers() {
    std::ofstream aout("answer.txt");
    for (int i = 0; i < 10; ++i) {
        std::string ans;
        std::cout << i + 1 << ": ";
        std::cin >> ans;
        aout << i + 1 << ". " << (char)toupper(ans[0]) << "\n";
    }

    aout.close();
    std::cout << "Answers updated .\n";
}


const int MAX_QUESTIONS = 10;


std::string encoder(std::string pass) {
    std::string result;
    for (char c : pass) {
        result += static_cast<char>(c + 3);
    }
    return result;
}

void start_test(const std::string& login) {
    std::string questions[MAX_QUESTIONS];
    std::string answers_user[MAX_QUESTIONS];
    std::string answers_correct[MAX_QUESTIONS];
    std::ifstream qfile("questions.txt");
    std::ifstream afile("answer.txt");
    int count = 0;
    std::string line;


    while (count < MAX_QUESTIONS && std::getline(qfile, line)) {
        questions[count] = line;
        count++;
    }
    qfile.close();

    for (int i = 0; i < count; ++i) {
        if (std::getline(afile, line)) {
            std::istringstream iss(line);
            std::string numdot, ans;
            iss >> numdot >> ans;
            answers_correct[i] = ans;
        }
    }
    afile.close();

 
    std::cout << "\n===== TEST =====\n";
    for (int i = 0; i < count; ++i) {
        std::cout << "Q" << i + 1 << ": " << questions[i] << "\n";
    }


    std::cout << "\nEnter your answers (Use probel):\n";
    for (int i = 0; i < count; ++i) {
        std::cin >> answers_user[i];
    }


    int answerr = 0;
    int persantege = 0;
    int mark = 2;
    for (int i = 0; i < count; ++i) {
        if (!answers_user[i].empty() && !answers_correct[i].empty() &&
            toupper(answers_user[i][0]) == toupper(answers_correct[i][0])) {
            answerr++;
            mark++;
            persantege = answerr * 10;

        }
    }


    std::ofstream res("result.txt", std::ios::app);
    res << login << " -- Correct answers: " << answerr
    << " | Your mark is: " << mark
    << " | Your result in percentage: " << persantege << "%" << std::endl;
    res.close();


 
}


int main() {
    int main_choice;
    std::cout << "1. Auth\n2. Register\n\n";
    std::cin >> main_choice;

    if (main_choice == 1) {
        std::string login, pass;
        std::cout << "Enter login and password:\n";
        std::cin >> login >> pass;
        pass = encoder(pass);

        std::ifstream file("user.txt");
        std::string line;
        bool auth = false;
        std::string role;
        while (std::getline(file, line)) {
            std::stringstream sssr(line);
            std::string db_user, db_pass, db_role;
            std::getline(sssr, db_user, ';');
            std::getline(sssr, db_pass, ';');
            std::getline(sssr, db_role, ';');

            if (login == db_user && pass == db_pass) {
                auth = true;
                role = db_role;
                break;
            }
        }
        file.close();

        if (auth) {
            if (login == "admin") {
                int a;
                std::cout << "1. View results\n";
                std::cout << "2. View users\n";
                std::cout << "3. Edit questions\n";
                std::cout << "4. Edit answers\n";
                std::cout << "Your choice: ";
                std::cin >> a;

            if (a == 1) {
                std::ifstream res("result.txt");
                std::string res_line;
                while (std::getline(res, res_line)) {
                    std::cout << res_line << std::endl;
                }
                res.close();
            } else if (a == 2) {
                std::ifstream usr("user.txt");
                std::string user_line;
                while (std::getline(usr, user_line)) {
                    std::cout << user_line << std::endl;
                }
                usr.close();
            } else if (a == 3) {
                edit_questions();
            } else if (a == 4) {
                edit_answers();
            } else {
                std::cout << "Invalid choice.\n";
            }

            } else {
                start_test(login);
            }
        } else {
            std::cout << "Auth Fail!\n";
        }
    } else if (main_choice == 2) {
        std::string login, pass_1, pass_2;
        bool err = false;

        std::cout << "Enter login, password, confirm password:\n";
        std::cin >> login >> pass_1 >> pass_2;

        std::ifstream file("user.txt");
        std::string line;
        while (std::getline(file, line)) {
            std::stringstream sssr(line);
            std::string db_login;
            std::getline(sssr, db_login, ';');
            if (db_login == login) {
                err = true;
                break;
            }
        }
        file.close();

        if (err) {
            std::cout << "User already exists!\n";
        } else if (pass_1 != pass_2) {
            std::cout << "Passwords do not match!\n";
        } else {
            std::ofstream file("user.txt", std::ios::app);
            file << login << ";" << encoder(pass_1) << ";guest\n";
            file.close();
            std::cout << "User registered successfully!\n";
            start_test(login);
        }
    } else {
        std::cout << "Error:.\n";
    }

    return 0;
}
