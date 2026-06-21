using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using KolekcjaPlytApp.Models;
using Microsoft.EntityFrameworkCore;

namespace KolekcjaPlytApp 
{
    public partial class MainWindow : Window
    {
        private readonly KolekcjaPlytContext _db = new();

        private Album _wybranyAlbum;
        private Artysta _wybranyArtysta;
        private Wytwornia _wybranaWytwornia;
        private Gatunek _wybranyGatunek;
        private Formaty _wybranyFormat;
        private Utwor _wybranyUtwor;
        private Pozyczajacy _wybranyKlient;
        private Egzemplarz _wybranyEgzemplarz;
        private Wypozyczenie _wybraneWypozyczenie;

        public MainWindow()
        {
            InitializeComponent();
            OdswiezWszystko();
        }

        private void OdswiezWszystko()
        {
            try
            {
                cmbArtysta.ItemsSource = _db.Artysta.ToList();
                cmbWytwornia.ItemsSource = _db.Wytwornia.ToList();
                dgAlbumy.ItemsSource = _db.Album.Include(a => a.IdArtystyNavigation).Include(a => a.IdWytworniNavigation).ToList();

                dgArtysci.ItemsSource = _db.Artysta.ToList();
                dgWytwornie.ItemsSource = _db.Wytwornia.ToList();
                dgGatunki.ItemsSource = _db.Gatunek.ToList();
                dgFormaty.ItemsSource = _db.Formaty.ToList();
                dgPozyczajacy.ItemsSource = _db.Pozyczajacy.ToList();

                cmbAlbumUtworu.ItemsSource = _db.Album.ToList();
                dgUtwory.ItemsSource = _db.Utwor.Include(u => u.IdAlbumuNavigation).ToList();

                cmbAlbumEgz.ItemsSource = _db.Album.ToList();
                cmbFormatEgz.ItemsSource = _db.Formaty.ToList();
                dgEgzemplarze.ItemsSource = _db.Egzemplarz
                                            .Include(e => e.IdAlbumuNavigation)
                                            .Include(e => e.IdFormatuNavigation)
                                            .ToList();

                cmbPozyczajacy.ItemsSource = _db.Pozyczajacy.ToList();

                cmbEgzemplarz.ItemsSource = _db.Egzemplarz
                                               .Include(e => e.IdAlbumuNavigation)
                                               .Include(e => e.IdFormatuNavigation)
                                               .ToList();

                dgWypozyczenia.ItemsSource = _db.Wypozyczenie
                                                .Include(w => w.IdPozyczajacegoNavigation)
                                                .Include(w => w.IdEgzemplarzaNavigation)
                                                    .ThenInclude(e => e.IdAlbumuNavigation)
                                                .Include(w => w.IdEgzemplarzaNavigation)
                                                    .ThenInclude(e => e.IdFormatuNavigation)
                                                .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd odświeżania bazy. Szczegóły: {ex.Message}");
            }
        }

        #region 1. ALBUMY
        private void dgAlbumy_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgAlbumy.SelectedItem is Album a)
            {
                _wybranyAlbum = a;
                txtTytulAlbumu.Text = a.Tytul;
                txtRokAlbumu.Text = a.RokPublikacji?.ToString();
                cmbArtysta.SelectedValue = a.IdArtysty;
                cmbWytwornia.SelectedValue = a.IdWytworni;
            }
        }
        private void BtnDodajAlbum_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTytulAlbumu.Text) || cmbArtysta.SelectedValue == null) return;
            _db.Album.Add(new Album
            {
                Tytul = txtTytulAlbumu.Text,
                RokPublikacji = int.TryParse(txtRokAlbumu.Text, out int r) ? r : null,
                IdArtysty = (int)cmbArtysta.SelectedValue,
                IdWytworni = (int?)cmbWytwornia.SelectedValue
            });
            _db.SaveChanges(); OdswiezWszystko();
        }
        private void BtnEdytujAlbum_Click(object sender, RoutedEventArgs e)
        {
            if (_wybranyAlbum != null)
            {
                _wybranyAlbum.Tytul = txtTytulAlbumu.Text;
                _wybranyAlbum.RokPublikacji = int.TryParse(txtRokAlbumu.Text, out int r) ? r : null;
                _wybranyAlbum.IdArtysty = (int)cmbArtysta.SelectedValue;
                _wybranyAlbum.IdWytworni = (int?)cmbWytwornia.SelectedValue;
                _db.SaveChanges(); OdswiezWszystko();
            }
        }
        private void BtnUsunAlbum_Click(object sender, RoutedEventArgs e)
        {
            if (_wybranyAlbum != null) { _db.Album.Remove(_wybranyAlbum); _db.SaveChanges(); OdswiezWszystko(); }
        }
        #endregion

        #region 2. ARTYŚCI
        private void dgArtysci_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgArtysci.SelectedItem is Artysta a) { _wybranyArtysta = a; txtNazwaArtysty.Text = a.Nazwa; }
        }
        private void BtnDodajArtyste_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNazwaArtysty.Text)) return;
            _db.Artysta.Add(new Artysta { Nazwa = txtNazwaArtysty.Text }); _db.SaveChanges(); OdswiezWszystko();
        }
        private void BtnEdytujArtyste_Click(object sender, RoutedEventArgs e)
        {
            if (_wybranyArtysta != null) { _wybranyArtysta.Nazwa = txtNazwaArtysty.Text; _db.SaveChanges(); OdswiezWszystko(); }
        }
        private void BtnUsunArtyste_Click(object sender, RoutedEventArgs e)
        {
            if (_wybranyArtysta != null) { try { _db.Artysta.Remove(_wybranyArtysta); _db.SaveChanges(); OdswiezWszystko(); } catch { MessageBox.Show("Ten Artysta jest przypisany do płyt, nie można go usunąć."); } }
        }
        #endregion

        #region 3. WYTWÓRNIE
        private void dgWytwornie_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgWytwornie.SelectedItem is Wytwornia w) { _wybranaWytwornia = w; txtNazwaWytworni.Text = w.Nazwa; }
        }
        private void BtnDodajWytwornie_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNazwaWytworni.Text)) return;
            _db.Wytwornia.Add(new Wytwornia { Nazwa = txtNazwaWytworni.Text }); _db.SaveChanges(); OdswiezWszystko();
        }
        private void BtnEdytujWytwornie_Click(object sender, RoutedEventArgs e)
        {
            if (_wybranaWytwornia != null) { _wybranaWytwornia.Nazwa = txtNazwaWytworni.Text; _db.SaveChanges(); OdswiezWszystko(); }
        }
        private void BtnUsunWytwornie_Click(object sender, RoutedEventArgs e)
        {
            if (_wybranaWytwornia != null) { try { _db.Wytwornia.Remove(_wybranaWytwornia); _db.SaveChanges(); OdswiezWszystko(); } catch { MessageBox.Show("Ta Wytwórnia jest przypisana do płyt, nie można jej usunąć."); } }
        }
        #endregion

        #region 4. GATUNKI
        private void dgGatunki_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgGatunki.SelectedItem is Gatunek g) { _wybranyGatunek = g; txtNazwaGatunku.Text = g.Nazwa; }
        }
        private void BtnDodajGatunek_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNazwaGatunku.Text)) return;
            _db.Gatunek.Add(new Gatunek { Nazwa = txtNazwaGatunku.Text }); _db.SaveChanges(); OdswiezWszystko();
        }
        private void BtnEdytujGatunek_Click(object sender, RoutedEventArgs e)
        {
            if (_wybranyGatunek != null) { _wybranyGatunek.Nazwa = txtNazwaGatunku.Text; _db.SaveChanges(); OdswiezWszystko(); }
        }
        private void BtnUsunGatunek_Click(object sender, RoutedEventArgs e)
        {
            if (_wybranyGatunek != null) { _db.Gatunek.Remove(_wybranyGatunek); _db.SaveChanges(); OdswiezWszystko(); }
        }
        #endregion

        #region 5. UTWORY
        private void dgUtwory_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgUtwory.SelectedItem is Utwor u) { _wybranyUtwor = u; txtTytulUtworu.Text = u.Tytul; cmbAlbumUtworu.SelectedValue = u.IdAlbumu; }
        }
        private void BtnDodajUtwor_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTytulUtworu.Text) || cmbAlbumUtworu.SelectedValue == null) return;
            _db.Utwor.Add(new Utwor { Tytul = txtTytulUtworu.Text, IdAlbumu = (int)cmbAlbumUtworu.SelectedValue }); _db.SaveChanges(); OdswiezWszystko();
        }
        private void BtnEdytujUtwor_Click(object sender, RoutedEventArgs e)
        {
            if (_wybranyUtwor != null) { _wybranyUtwor.Tytul = txtTytulUtworu.Text; _wybranyUtwor.IdAlbumu = (int)cmbAlbumUtworu.SelectedValue; _db.SaveChanges(); OdswiezWszystko(); }
        }
        private void BtnUsunUtwor_Click(object sender, RoutedEventArgs e)
        {
            if (_wybranyUtwor != null) { _db.Utwor.Remove(_wybranyUtwor); _db.SaveChanges(); OdswiezWszystko(); }
        }
        #endregion

        #region 6. FORMATY
        private void dgFormaty_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgFormaty.SelectedItem is Formaty f) { _wybranyFormat = f; txtTypNosnika.Text = f.TypNosnika; }
        }
        private void BtnDodajFormat_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTypNosnika.Text)) return;
            _db.Formaty.Add(new Formaty { TypNosnika = txtTypNosnika.Text }); _db.SaveChanges(); OdswiezWszystko();
        }
        private void BtnEdytujFormat_Click(object sender, RoutedEventArgs e)
        {
            if (_wybranyFormat != null) { _wybranyFormat.TypNosnika = txtTypNosnika.Text; _db.SaveChanges(); OdswiezWszystko(); }
        }
        private void BtnUsunFormat_Click(object sender, RoutedEventArgs e)
        {
            if (_wybranyFormat != null) { try { _db.Formaty.Remove(_wybranyFormat); _db.SaveChanges(); OdswiezWszystko(); } catch { MessageBox.Show("Ten format ma przypisane Egzemplarze. Nie można go usunąć."); } }
        }
        #endregion

        #region 7. POŻYCZAJĄCY (KLIENCI)
        private void dgPozyczajacy_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgPozyczajacy.SelectedItem is Pozyczajacy p) { _wybranyKlient = p; txtImie.Text = p.Imie; txtNazwisko.Text = p.Nazwisko; }
        }
        private void BtnDodajKlienta_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtImie.Text) || string.IsNullOrWhiteSpace(txtNazwisko.Text)) return;
            _db.Pozyczajacy.Add(new Pozyczajacy { Imie = txtImie.Text, Nazwisko = txtNazwisko.Text }); _db.SaveChanges(); OdswiezWszystko();
        }
        private void BtnEdytujKlienta_Click(object sender, RoutedEventArgs e)
        {
            if (_wybranyKlient != null) { _wybranyKlient.Imie = txtImie.Text; _wybranyKlient.Nazwisko = txtNazwisko.Text; _db.SaveChanges(); OdswiezWszystko(); }
        }
        private void BtnUsunKlienta_Click(object sender, RoutedEventArgs e)
        {
            if (_wybranyKlient != null) { try { _db.Pozyczajacy.Remove(_wybranyKlient); _db.SaveChanges(); OdswiezWszystko(); } catch { MessageBox.Show("Klient ma aktywne wypożyczenia. Najpierw je zwróć."); } }
        }
        #endregion

        #region 8. EGZEMPLARZE ORAZ 9. WYPOŻYCZENIA
        private void dgEgzemplarze_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgEgzemplarze.SelectedItem is Egzemplarz egz) { _wybranyEgzemplarz = egz; cmbAlbumEgz.SelectedValue = egz.IdAlbumu; cmbFormatEgz.SelectedValue = egz.IdFormatu; }
        }
        private void BtnDodajEgzemplarz_Click(object sender, RoutedEventArgs e)
        {
            if (cmbAlbumEgz.SelectedValue == null || cmbFormatEgz.SelectedValue == null) return;
            _db.Egzemplarz.Add(new Egzemplarz { IdAlbumu = (int)cmbAlbumEgz.SelectedValue, IdFormatu = (int)cmbFormatEgz.SelectedValue }); _db.SaveChanges(); OdswiezWszystko();
        }
        private void BtnUsunEgzemplarz_Click(object sender, RoutedEventArgs e)
        {
            if (_wybranyEgzemplarz != null) { try { _db.Egzemplarz.Remove(_wybranyEgzemplarz); _db.SaveChanges(); OdswiezWszystko(); } catch { MessageBox.Show("Egzemplarz jest na liście wypożyczeń!"); } }
        }

        private void dgWypozyczenia_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgWypozyczenia.SelectedItem is Wypozyczenie w)
            {
                _wybraneWypozyczenie = w;
            }
        }

        private void BtnWypozycz_Click(object sender, RoutedEventArgs e)
        {
            if (cmbPozyczajacy.SelectedValue != null && cmbEgzemplarz.SelectedValue != null)
            {
                try
                {
                    _db.Wypozyczenie.Add(new Wypozyczenie
                    {
                        IdPozyczajacego = (int)cmbPozyczajacy.SelectedValue,
                        IdEgzemplarza = (int)cmbEgzemplarz.SelectedValue,
                        DataWydania = DateOnly.FromDateTime(DateTime.Now)
                    });
                    _db.SaveChanges();
                    OdswiezWszystko();
                    MessageBox.Show("Pomyślnie zarejestrowano wypożyczenie!", "Sukces");
                }
                catch (DbUpdateException ex)
                {
                    string wiadomosc = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                    MessageBox.Show($"Baza odrzuciła operację (sprawdź, czy płyta nie jest już wypożyczona):\n\n{wiadomosc}", "Odmowa", MessageBoxButton.OK, MessageBoxImage.Warning);
                    _db.ChangeTracker.Clear();
                }
            }
            else { MessageBox.Show("Wybierz klienta i egzemplarz!"); }
        }

        private void BtnZwroc_Click(object sender, RoutedEventArgs e)
        {
            if (_wybraneWypozyczenie == null)
            {
                MessageBox.Show("Zaznacz najpierw w tabeli wypożyczenie, które chcesz zwrócić.", "Informacja");
                return;
            }

            if (_wybraneWypozyczenie.RzeczywistaDataZwrotu != null)
            {
                MessageBox.Show("Ten egzemplarz został już zwrócony!", "Uwaga", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                
                _wybraneWypozyczenie.RzeczywistaDataZwrotu = DateOnly.FromDateTime(DateTime.Now);
                _db.SaveChanges(); 

                OdswiezWszystko();
                MessageBox.Show("Pomyślnie odnotowano zwrot egzemplarza!", "Sukces");
            }
            catch (DbUpdateException ex)
            {
                string wiadomosc = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show($"Błąd bazy danych przy zwrocie:\n\n{wiadomosc}", "Błąd", MessageBoxButton.OK, MessageBoxImage.Warning);
                _db.ChangeTracker.Clear();
            }
        }
        #endregion
    }
}