using Microsoft.EntityFrameworkCore;
using Olympiads.EF;
using Olympiads.EF.Entities;

namespace Olympiads
{
	internal class Program
	{
		public static void OlympicsMenu()
		{
			Console.WriteLine(@"
1. Add an Entity
2. Show info of Entities
3. Edit Entities
4. Delete Entities
5. Show specific info
6. Exit");
		}

		public static void EntitySelect()
		{
			Console.WriteLine(@"Select Entity:
1. Country
2. City
3. Olympiad
4. Sport
5. Athlete
6. Result (Medal)");
		}
		public static void SystemPause()
		{
			Console.WriteLine("Press any key to continue. . .");
			Console.ReadKey();
		}

		static void Main(string[] args)
		{
			DataContext _data_context = new DataContext();

			bool running = true;

			while (running)
			{
				Console.Clear();
				OlympicsMenu();

				int menu_select = Convert.ToInt32(Console.ReadLine());
				Console.Clear();

				if (menu_select >= 1 && menu_select <= 4)
				{
					EntitySelect();

					int Entity_Select = Convert.ToInt32(Console.ReadLine());

					if (menu_select == 1)
					{
						if (Entity_Select == 1)
						{

							Console.WriteLine("Enter the Country name: ");
							string? CountryName = Console.ReadLine();
							if (CountryName == null)
							{
								Console.WriteLine("You gotta enter smth..");
								CountryName = Console.ReadLine();
							}

							_data_context.Add(new Country { Id = Guid.NewGuid(), Name = CountryName, CreatedAt = DateTime.Now });
							_data_context.SaveChanges();
						}
						else if (Entity_Select == 2)
						{
							if (_data_context.Countries.ToList().Count == 0)
							{
								Console.WriteLine("Country list empty.. Make a country entry before making a city!");
							}
							else
							{
								Console.WriteLine("Enter the City name: ");
								string? CityName = Console.ReadLine();
								if (CityName == null)
								{
									Console.WriteLine("You gotta enter smth..");
									CityName = Console.ReadLine();
								}


								City? CityEntity = null;
								bool Country_Selected = false;
								while (!Country_Selected)
								{
									try
									{
										int number = 0;
										foreach (var item in _data_context.Countries)
										{
											number++;
											Console.WriteLine("{0}. {1}", number, item.Name);
										}

										Console.WriteLine("Select one of the Countries by typing the number of it: ");
										int Country_Select = Convert.ToInt32(Console.ReadLine());
										CityEntity = new City { Id = Guid.NewGuid(), CountryId = _data_context.Countries.ToList()[Country_Select - 1].Id, Name = CityName, CreatedAt = DateTime.Now };
										Country_Selected = true;
									}
									catch
									{
										Console.WriteLine("Country does not exist!");
									}
								}


								_data_context.Add<City>(CityEntity);
								_data_context.SaveChanges();
							}
						}
						else if (Entity_Select == 3)
						{
							if (_data_context.Countries.ToList().Count == 0)
							{
								Console.WriteLine("Country list empty.. Make a country entry before making an Olympiad entry!");
							}
							else if (_data_context.Cities.ToList().Count == 0)
							{
								Console.WriteLine("City list empty.. Make a city entry before making an Olympiad entry!");
							}
							else
							{
								Console.WriteLine("Enter the Olympiad name: ");
								string? OlympiadName = Console.ReadLine();
								if (OlympiadName == null)
								{
									Console.WriteLine("You gotta enter smth..");
									OlympiadName = Console.ReadLine();
								}
								Console.WriteLine("Enter the year Olympiad took place in:");

								int year = Convert.ToInt32(Console.ReadLine());

								Console.WriteLine(@$"1. Summer
2. Winter
Select in which season the olympiad took place: ");
								OlympiadSeason olympiadSeason = (OlympiadSeason)Convert.ToInt32(Console.ReadLine());

								Olympiad? OlympiadEntity = null;
								bool Country_Selected = false;
								while (!Country_Selected)
								{
									try
									{
										int number = 0;
										foreach (var item in _data_context.Countries)
										{
											number++;
											Console.WriteLine("{0}. {1}", number, item.Name);
										}

										Console.WriteLine("Select one of the Countries by typing the number of it: ");
										int Country_Select = Convert.ToInt32(Console.ReadLine());

										number = 0;
										foreach (var item in _data_context.Cities)
										{
											number++;
											Console.WriteLine("{0}. {1}", number, item.Name);
										}

										Console.WriteLine("Select one of the Cities by typing the number of it: ");
										int City_Select = Convert.ToInt32(Console.ReadLine());

										OlympiadEntity = new Olympiad { Id = Guid.NewGuid(), CountryId = _data_context.Countries.ToList()[Country_Select - 1].Id, CityId = _data_context.Cities.ToList()[City_Select - 1].Id, Name = OlympiadName, Year = year, Season = olympiadSeason, CreatedAt = DateTime.Now };
										Country_Selected = true;
									}
									catch
									{
										Console.WriteLine("Country or city does not exist!");
									}
								}


								_data_context.Add<Olympiad>(OlympiadEntity);
								_data_context.SaveChanges();
							}
						}
						else if (Entity_Select == 4)
						{
							if (_data_context.Olympiads.ToList().Count == 0)
							{
								Console.WriteLine("Olympiad list empty.. Make an Olympiad entry before making a Sport Entry!");
							}
							else
							{
								Console.WriteLine("Enter the Sport name: ");
								string? SportName = Console.ReadLine();
								if (SportName == null)
								{
									Console.WriteLine("You gotta enter smth..");
									SportName = Console.ReadLine();
								}


								Sport? SportEntity = null;
								bool Olympiad_Selected = false;
								while (!Olympiad_Selected)
								{
									try
									{
										int number = 0;
										foreach (var item in _data_context.Olympiads)
										{
											number++;
											Console.WriteLine("{0}. {1}", number, item.Name);
										}

										Console.WriteLine("Select one of the Olympiads by typing the number of it: ");
										int Olympiad_Select = Convert.ToInt32(Console.ReadLine());
										SportEntity = new Sport { Id = Guid.NewGuid(), OlympiadId = _data_context.Olympiads.ToList()[Olympiad_Select - 1].Id, Name = SportName, CreatedAt = DateTime.Now };
										Olympiad_Selected = true;
									}
									catch
									{
										Console.WriteLine("Olympiad does not exist!");
									}
								}


								_data_context.Add<Sport>(SportEntity);
								_data_context.SaveChanges();
							}

						}
						else if (Entity_Select == 5)
						{
							if (_data_context.Countries.ToList().Count == 0)
							{
								Console.WriteLine("Country list empty.. Make a country entry before making an Athlete entry!");
							}
							else if (_data_context.Olympiads.ToList().Count == 0)
							{
								Console.WriteLine("Olympiad list empty.. Make an Olympiad entry before making an Athlete entry!");
							}
							else if (_data_context.Sports.ToList().Count == 0)
							{
								Console.WriteLine("Sport list empty.. Make a Sport entry before making an Athlete entry!");
							}
							else
							{
								Console.WriteLine("Enter the Olympiad name: ");
								string? OlympiadName = Console.ReadLine();
								if (OlympiadName == null)
								{
									Console.WriteLine("You gotta enter smth..");
									OlympiadName = Console.ReadLine();
								}


								Athlete? AthleteEntity = null;
								bool Country_Selected = false;
								while (!Country_Selected)
								{
									try
									{
										int number = 0;
										foreach (var item in _data_context.Countries)
										{
											number++;
											Console.WriteLine("{0}. {1}", number, item.Name);
										}

										Console.WriteLine("Select one of the Countries by typing the number of it: ");
										int Country_Select = Convert.ToInt32(Console.ReadLine());

										number = 0;
										foreach (var item in _data_context.Olympiads)
										{
											number++;
											Console.WriteLine("{0}. {1}", number, item.Name);
										}

										Console.WriteLine("Select one of the Olympiads by typing the number of it: ");
										int Olympiad_Select = Convert.ToInt32(Console.ReadLine());

										number = 0;
										foreach (var item in _data_context.Sports)
										{
											number++;
											Console.WriteLine("{0}. {1}", number, item.Name);
										}

										Console.WriteLine("Select one of the Sports by typing the number of it: ");
										int Sport_Select = Convert.ToInt32(Console.ReadLine());

										AthleteEntity = new Athlete { Id = Guid.NewGuid(), CountryId = _data_context.Countries.ToList()[Country_Select - 1].Id, OlympiadId = _data_context.Olympiads.ToList()[Olympiad_Select - 1].Id, SportId = _data_context.Sports.ToList()[Sport_Select - 1].Id, Name = OlympiadName, CreatedAt = DateTime.Now };
										Country_Selected = true;
									}
									catch
									{
										Console.WriteLine("Country or Olympiad or Sport does not exist!");
									}
								}


								_data_context.Add<Athlete>(AthleteEntity);
								_data_context.SaveChanges();
							}
						}
						else if (Entity_Select == 6)
						{
							if (_data_context.Athletes.ToList().Count == 0)
							{
								Console.WriteLine("Athlete list empty.. Make a Athlete entry before making an Athlete entry!");
							}
							else if (_data_context.Olympiads.ToList().Count == 0)
							{
								Console.WriteLine("Olympiad list empty.. Make an Olympiad entry before making an Athlete entry!");
							}
							else if (_data_context.Sports.ToList().Count == 0)
							{
								Console.WriteLine("Sport list empty.. Make a Sport entry before making an Athlete entry!");
							}
							else
							{
								List<MedalType> MedalTypes = Enum.GetValues<MedalType>().ToList();

								int number = 0;
								foreach (MedalType type in MedalTypes)
								{
									number++;
									Console.WriteLine("{0}. {1}", number, type);
								}

								MedalType medalType = (MedalType)Convert.ToInt32(Console.ReadLine());

								Result? ResultEntity = null;
								bool Country_Selected = false;
								while (!Country_Selected)
								{
									try
									{
										number = 0;
										foreach (var item in _data_context.Olympiads)
										{
											number++;
											Console.WriteLine("{0}. {1}", number, item.Name);
										}

										Console.WriteLine("Select one of the Olympiads by typing the number of it: ");
										int Olympiad_Select = Convert.ToInt32(Console.ReadLine());

										number = 0;
										foreach (var item in _data_context.Sports)
										{
											number++;
											Console.WriteLine("{0}. {1}", number, item.Name);
										}

										Console.WriteLine("Select one of the Sports by typing the number of it: ");
										int Sport_Select = Convert.ToInt32(Console.ReadLine());

										number = 0;
										foreach (var item in _data_context.Athletes)
										{
											number++;
											Console.WriteLine("{0}. {1}", number, item.Name);
										}

										Console.WriteLine("Select one of the Athletes by typing the number of it: ");
										int Athlete_Select = Convert.ToInt32(Console.ReadLine());

										ResultEntity = new Result { Id = Guid.NewGuid(), AthleteId = _data_context.Athletes.ToList()[Athlete_Select - 1].Id, OlympiadId = _data_context.Olympiads.ToList()[Olympiad_Select - 1].Id, SportId = _data_context.Sports.ToList()[Sport_Select - 1].Id, Medal = medalType, CreatedAt = DateTime.Now };
										Country_Selected = true;
									}
									catch
									{
										Console.WriteLine("Athlete or Olympiad or Sport does not exist!");
									}
								}


								_data_context.Add<Result>(ResultEntity);
								_data_context.SaveChanges();
							}
						}
						Console.WriteLine("Entity added!");
						SystemPause();
					}
					else if (menu_select == 2)
					{
						Console.WriteLine(@"
1. Show specific Entry
2. Show all Entries");
						int Show_Select = Convert.ToInt32(Console.ReadLine());

						if (Show_Select == 1)
						{
							int number = 0;
							switch (Entity_Select)
							{
								case 1:
									var country_list = _data_context.Countries.Where(e => e.DeletedAt == null).ToList();
									foreach (var item in country_list)
									{
										number++;
										Console.WriteLine("{0}. {1}", number, item.Name);
									}
									break;
								case 2:
									var city_list = _data_context.Cities.Where(e => e.DeletedAt == null).ToList();
									foreach (var item in city_list)
									{
										number++;
										Console.WriteLine("{0}. {1}", number, item.Name);
									}
									break;
								case 3:
									var olympiad_list = _data_context.Olympiads.Where(e => e.DeletedAt == null).ToList();
									foreach (var item in olympiad_list)
									{
										number++;
										Console.WriteLine("{0}. {1}", number, item.Name);
									}
									break;
								case 4:
									var sport_list = _data_context.Sports.Where(e => e.DeletedAt == null).ToList();
									foreach (var item in sport_list)
									{
										number++;
										Console.WriteLine("{0}. {1}", number, item.Name);
									}
									break;
								case 5:
									var athlete_list = _data_context.Athletes.Where(e => e.DeletedAt == null).ToList();
									foreach (var item in athlete_list)
									{
										number++;
										Console.WriteLine("{0}. {1}", number, item.Name);
									}
									break;
								case 6:
									var result_list = _data_context.Results.Where(e => e.DeletedAt == null).ToList();
									foreach (var item in result_list)
									{
										number++;
										Console.WriteLine("{0}. {1}", number, $"{item.Medal} medal for {item.Athlete.Name}");
									}
									break;
							}

							bool print_entity = false;

							while (!print_entity)
							{
								try
								{
									Console.WriteLine("Select one of the numbers: ");
									int selection = Convert.ToInt32(Console.ReadLine()) - 1;

									switch (Entity_Select)
									{
										case 1:
											var country_list = _data_context.Countries.Where(e => e.DeletedAt == null).ToList();
											Console.WriteLine(country_list[selection]);
											break;
										case 2:
											var city_list = _data_context.Cities.Where(e => e.DeletedAt == null).ToList();
											Console.WriteLine(city_list[selection]);
											break;
										case 3:
											var olympiad_list = _data_context.Olympiads.Where(e => e.DeletedAt == null).Include(o => o.Country).Include(o => o.City).ToList();
											Console.WriteLine(olympiad_list[selection]);
											break;
										case 4:
											var sport_list = _data_context.Sports.Where(e => e.DeletedAt == null).ToList();
											Console.WriteLine(sport_list[selection]);
											break;
										case 5:
											var athlete_list = _data_context.Athletes.Where(e => e.DeletedAt == null).ToList();
											Console.WriteLine(athlete_list[selection]);
											break;
										case 6:
											var result_list = _data_context.Results.Where(e => e.DeletedAt == null).ToList();
											Console.WriteLine(result_list[selection]);
											break;
									}
									print_entity = true;
								}
								catch
								{
									Console.WriteLine("Out of Range! Try again.");
								}
							}

						}
						else if (Show_Select == 2)
						{
							switch (Entity_Select)
							{
								case 1:
									var country_list = _data_context.Countries.Where(e => e.DeletedAt == null).ToList();
									if (country_list.Count == 0)
									{
										Console.WriteLine("Country table empty!");
									}
									else
									{
										foreach (var item in country_list)
										{
											Console.WriteLine(item);
										}

									}
									break;
								case 2:
									var city_list = _data_context.Cities.Where(e => e.DeletedAt == null).ToList();
									if (city_list.Count == 0)
									{
										Console.WriteLine("City table empty!");
									}
									else
									{
										foreach (var item in city_list)
										{
											Console.WriteLine(item);
										}
									}
									break;
								case 3:
									var olympiad_list = _data_context.Olympiads.Where(e => e.DeletedAt == null).ToList();
									if (olympiad_list.Count == 0)
									{
										Console.WriteLine("Olympiad table empty!");
									}
									else
									{
										foreach (var item in olympiad_list)
										{
											Console.WriteLine(item);
										}
									}
									break;
								case 4:
									var sport_list = _data_context.Sports.Where(e => e.DeletedAt == null).ToList();
									if (sport_list.Count == 0)
									{
										Console.WriteLine("Sport Table empty!");
									}
									else
									{
										foreach (var item in sport_list)
										{
											Console.WriteLine(item);
										}
									}
									break;
								case 5:
									var athlete_list = _data_context.Athletes.Where(e => e.DeletedAt == null).ToList();
									if (athlete_list.Count == 0)
									{
										Console.WriteLine("Athlete Table empty!");
									}
									else
									{
										foreach (var item in athlete_list)
										{
											Console.WriteLine(item);
										}
									}
									break;
								case 6:
									var result_list = _data_context.Results.Where(e => e.DeletedAt == null).ToList();
									if (result_list.Count == 0)
									{
										Console.WriteLine("Result Table empty!");
									}
									else
									{
										foreach (var item in result_list)
										{
											Console.WriteLine(item);
										}
									}
									break;
							}
						}
						SystemPause();
					}
					else if (menu_select == 3)
					{
						if (Entity_Select == 1)
						{
							if (_data_context.Countries.Where(c => c.DeletedAt == null).ToList().Count == 0)
							{
								Console.WriteLine("Country table empty!");
							}
							else
							{
								var country_list = _data_context.Countries.Where(c => c.DeletedAt == null).ToList();
								for (int i = 0; i < country_list.Count; i++)
								{
									Console.WriteLine($"{i + 1}. {country_list[i].Name}");
								}
								Console.WriteLine("Select a Country: ");
								int country_select = Convert.ToInt32(Console.ReadLine());
								Console.Clear();
								Console.WriteLine("You can only edit the name soo..");
								Console.WriteLine("Enter the new name: ");
								string? newName = Console.ReadLine();
								if (newName == null)
								{
									Console.WriteLine("You gotta enter smth..");
									newName = Console.ReadLine();
								}
								var item = country_list[country_select - 1];
								item.Name = newName;
								_data_context.SaveChanges();
							}
							Console.WriteLine("Country entry Edited!");
							SystemPause();
						}
						else if (Entity_Select == 2)
						{
							if (_data_context.Cities.Where(c => c.DeletedAt == null).ToList().Count == 0)
							{
								Console.WriteLine("City table empty!");
							}
							else
							{
								var city_list = _data_context.Cities.Where(c => c.DeletedAt == null).ToList();
								for (int i = 0; i < city_list.Count; i++)
								{
									Console.WriteLine($"{i + 1}. {city_list[i].Name}");
								}
								int city_select = Convert.ToInt32(Console.ReadLine());
								var item = city_list[city_select - 1];
								Console.WriteLine(@"Choose what to edit:
1. Edit Name
2. Edit Country");
								int edit_selection = Convert.ToInt32(Console.ReadLine());
								if (edit_selection == 1)
								{
									Console.WriteLine("Enter the new name: ");
									string? newName = Console.ReadLine();
									if (newName == null)
									{
										Console.WriteLine("You gotta enter smth..");
										newName = Console.ReadLine();
									}
									item.Name = newName;
								}
								else if (edit_selection == 2)
								{
									var country_list = _data_context.Countries.Where(c => c.DeletedAt == null).ToList();
									for (int i = 0; i < country_list.Count; i++)
									{
										Console.WriteLine($"{i + 1}. {country_list[i].Name}");
									}
									Console.WriteLine("Select a new Country to be assigned to this city entry: ");
									int country_select = Convert.ToInt32(Console.ReadLine());
									item.CountryId = country_list[country_select].Id;
								}
								_data_context.SaveChanges();
							}
							Console.WriteLine("City entry Edited!");
							SystemPause();
						}
						else if (Entity_Select == 3)
						{
							if (_data_context.Olympiads.Where(o => o.DeletedAt == null).ToList().Count == 0)
							{
								Console.WriteLine("Olympiad table empty!");
							}
							else
							{
								var olympiad_list = _data_context.Olympiads.Where(c => c.DeletedAt == null).ToList();
								for (int i = 0; i < olympiad_list.Count; i++)
								{
									Console.WriteLine($"{i + 1}. {olympiad_list[i].Name}");
								}
								int olympiad_select = Convert.ToInt32(Console.ReadLine());
								var item = olympiad_list[olympiad_select - 1];
								Console.WriteLine(@"Choose what to edit:
1. Edit Name
2. Edit Country
3. Edit City
4. Edit Year
5. Edit Season");
								int edit_selection = Convert.ToInt32(Console.ReadLine());
								if (edit_selection == 1)
								{
									Console.WriteLine("Enter the new name: ");
									string? newName = Console.ReadLine();
									if (newName == null)
									{
										Console.WriteLine("You gotta enter smth..");
										newName = Console.ReadLine();
									}
									item.Name = newName;
								}
								else if (edit_selection == 2)
								{
									var country_list = _data_context.Countries.Where(c => c.DeletedAt == null).ToList();
									for (int i = 0; i < country_list.Count; i++)
									{
										Console.WriteLine($"{i + 1}. {country_list[i].Name}");
									}
									Console.WriteLine("Select a new Country to be assigned to this olympiad entry: ");
									int country_select = Convert.ToInt32(Console.ReadLine());
									item.CountryId = country_list[country_select].Id;
								}
								else if (edit_selection == 3)
								{
									var city_list = _data_context.Cities.Where(c => c.DeletedAt == null).ToList();
									for (int i = 0; i < city_list.Count; i++)
									{
										Console.WriteLine($"{i + 1}. {city_list[i].Name}");
									}
									Console.WriteLine("Select a new City to be assigned to this olympiad entry: ");
									int city_select = Convert.ToInt32(Console.ReadLine());
									item.CityId = city_list[city_select].Id;
								}
								else if (edit_selection == 4)
								{
									Console.WriteLine("Enter the new year: ");
									int newYear = Convert.ToInt32(Console.ReadLine());
									item.Year = newYear;
								}
								else if (edit_selection == 5)
								{
									Console.WriteLine(@"1. Summer
2. Winter
Select the new season:");
									OlympiadSeason season = (OlympiadSeason)Convert.ToInt32(Console.ReadLine());
									item.Season = season;
								}
								_data_context.SaveChanges();
							}
							Console.WriteLine("Olympiad entry Edited!");
							SystemPause();
						}
						else if (Entity_Select == 4)
						{
							if (_data_context.Sports.Where(s => s.DeletedAt == null).ToList().Count == 0)
							{
								Console.WriteLine("Sport Table empty!");
							}
							else
							{
								var sport_list = _data_context.Sports.Where(c => c.DeletedAt == null).ToList();
								for (int i = 0; i < sport_list.Count; i++)
								{
									Console.WriteLine($"{i + 1}. {sport_list[i].Name}");
								}
								int sport_select = Convert.ToInt32(Console.ReadLine());
								var item = sport_list[sport_select - 1];
								Console.WriteLine(@"Choose what to edit:
1. Edit Name
2. Edit Country");
								int edit_selection = Convert.ToInt32(Console.ReadLine());
								if (edit_selection == 1)
								{
									Console.WriteLine("Enter the new name: ");
									string? newName = Console.ReadLine();
									if (newName == null)
									{
										Console.WriteLine("You gotta enter smth..");
										newName = Console.ReadLine();
									}
									item.Name = newName;
								}
								else if (edit_selection == 2)
								{
									var olympiad_list = _data_context.Countries.Where(c => c.DeletedAt == null).ToList();
									for (int i = 0; i < olympiad_list.Count; i++)
									{
										Console.WriteLine($"{i + 1}. {olympiad_list[i].Name}");
									}
									Console.WriteLine("Select a new Olympiad to be assigned to this sport entry: ");
									int olympiad_select = Convert.ToInt32(Console.ReadLine());
									item.OlympiadId = olympiad_list[olympiad_select].Id;
								}
								_data_context.SaveChanges();
							}
							Console.WriteLine("Sport entry Edited!");
							SystemPause();
						}
						else if (Entity_Select == 5)
						{
							if (_data_context.Athletes.Where(a => a.DeletedAt == null).ToList().Count == 0)
							{
								Console.WriteLine("Athlete Table empty!");
							}
							else
							{
								var athlete_list = _data_context.Athletes.Where(c => c.DeletedAt == null).ToList();
								for (int i = 0; i < athlete_list.Count; i++)
								{
									Console.WriteLine($"{i + 1}. {athlete_list[i].Name}");
								}
								int athlete_select = Convert.ToInt32(Console.ReadLine());
								var item = athlete_list[athlete_select - 1];
								Console.WriteLine(@"Choose what to edit:
1. Edit Name
2. Edit Country
3. Edit Olympiad
4. Edit Sport");
								int edit_selection = Convert.ToInt32(Console.ReadLine());
								if (edit_selection == 1)
								{
									Console.WriteLine("Enter the new name: ");
									string? newName = Console.ReadLine();
									if (newName == null)
									{
										Console.WriteLine("You gotta enter smth..");
										newName = Console.ReadLine();
									}
									item.Name = newName;
								}
								else if (edit_selection == 2)
								{
									var country_list = _data_context.Countries.Where(c => c.DeletedAt == null).ToList();
									for (int i = 0; i < country_list.Count; i++)
									{
										Console.WriteLine($"{i + 1}. {country_list[i].Name}");
									}
									Console.WriteLine("Select a new Country to be assigned to this athlete entry: ");
									int country_select = Convert.ToInt32(Console.ReadLine()) - 1;
									item.CountryId = country_list[country_select].Id;
								}
								else if (edit_selection == 3)
								{
									var olympiad_list = _data_context.Olympiads.Where(o => o.DeletedAt == null).ToList();
									for (int i = 0; i < olympiad_list.Count; i++)
									{
										Console.WriteLine($"{i + 1}. {olympiad_list[i].Name}");
									}
									Console.WriteLine("Select a new City to be assigned to this athlete entry: ");
									int olympiad_select = Convert.ToInt32(Console.ReadLine()) - 1;
									item.OlympiadId = olympiad_list[olympiad_select].Id;
								}
								else if (edit_selection == 4)
								{
									var sport_list = _data_context.Sports.Where(o => o.DeletedAt == null).ToList();
									for (int i = 0; i < sport_list.Count; i++)
									{
										Console.WriteLine($"{i + 1}. {sport_list[i].Name}");
									}
									Console.WriteLine("Select a new Sport to be assigned to this athlete entry: ");
									int sport_select = Convert.ToInt32(Console.ReadLine()) - 1;
									item.SportId = sport_list[sport_select].Id;
								}

								_data_context.SaveChanges();
							}
							Console.WriteLine("Athlete entry Edited!");
							SystemPause();
						}
						else if (Entity_Select == 6)
						{
							if (_data_context.Results.Where(r => r.DeletedAt == null).ToList().Count == 0)
							{
								Console.WriteLine("Result Table empty!");
							}
							else
							{
								var result_list = _data_context.Results.Where(c => c.DeletedAt == null).ToList();
								for (int i = 0; i < result_list.Count; i++)
								{
									Console.WriteLine($"{i + 1}. {result_list[i].Medal} for {result_list[i].Athlete.Name}");
								}
								int athlete_select = Convert.ToInt32(Console.ReadLine());
								var item = result_list[athlete_select - 1];
								Console.WriteLine(@"Choose what to edit:
1. Edit Medal type
2. Edit Olympiad
3. Edit Sport   
4. Edit Athlete");
								int edit_selection = Convert.ToInt32(Console.ReadLine());
								if (edit_selection == 1)
								{
									List<MedalType> MedalTypes = Enum.GetValues<MedalType>().ToList();
									int number = 0;
									foreach (MedalType type in MedalTypes)
									{
										number++;
										Console.WriteLine("{0}. {1}", number, type);
									}
									Console.WriteLine("Select the new Medal type: ");
									MedalType medalType = (MedalType)Convert.ToInt32(Console.ReadLine()) - 1;
									item.Medal = medalType;
								}
								else if (edit_selection == 2)
								{
									var olympiad_list = _data_context.Olympiads.Where(o => o.DeletedAt == null).ToList();
									for (int i = 0; i < olympiad_list.Count; i++)
									{
										Console.WriteLine($"{i + 1}. {olympiad_list[i].Name}");
									}
									Console.WriteLine("Select a new City to be assigned to this result entry: ");
									int olympiad_select = Convert.ToInt32(Console.ReadLine());
									item.OlympiadId = olympiad_list[olympiad_select].Id;
								}
								else if (edit_selection == 3)
								{
									var sport_list = _data_context.Sports.Where(o => o.DeletedAt == null).ToList();
									for (int i = 0; i < sport_list.Count; i++)
									{
										Console.WriteLine($"{i + 1}. {sport_list[i].Name}");
									}
									Console.WriteLine("Select a new Sport to be assigned to this result entry: ");
									int sport_select = Convert.ToInt32(Console.ReadLine());
									item.SportId = sport_list[sport_select].Id;
								}
								else if (edit_selection == 4)
								{
									var athlete_list = _data_context.Athletes.Where(c => c.DeletedAt == null).ToList();
									for (int i = 0; i < athlete_list.Count; i++)
									{
										Console.WriteLine($"{i + 1}. {athlete_list[i].Name}");
									}
									Console.WriteLine("Select a new Athlete to be assigned to this result entry: ");
									int country_select = Convert.ToInt32(Console.ReadLine());
									item.AthleteId = athlete_list[country_select].Id;
								}

								_data_context.SaveChanges();
							}
							Console.WriteLine("Result entry Edited!");
							SystemPause();
						}

					}
					else if (menu_select == 4)
					{
						switch (Entity_Select)
						{
							case 1:
								var country_list = _data_context.Countries.Where(c => c.DeletedAt == null).ToList();
								for (int i = 0; i < country_list.Count; i++)
								{
									Console.WriteLine($"{i + 1}. {country_list[i].Name}");
								}
								Console.WriteLine("Select which entry to delete: ");
								int country_select = Convert.ToInt32(Console.ReadLine()) - 1;
								var country = country_list[country_select];
								country.DeletedAt = DateTime.Now;
								_data_context.Update(country);
								break;
							case 2:
								var city_list = _data_context.Cities.Where(c => c.DeletedAt == null).ToList();
								for (int i = 0; i < city_list.Count; i++)
								{
									Console.WriteLine($"{i + 1}. {city_list[i].Name}");
								}
								Console.WriteLine("Select which entry to delete: ");
								int city_select = Convert.ToInt32(Console.ReadLine()) - 1;
								var city = city_list[city_select];
								city.DeletedAt = DateTime.Now;
								_data_context.Update(city);
								break;
							case 3:
								var olympiad_list = _data_context.Olympiads.Where(c => c.DeletedAt == null).ToList();
								for (int i = 0; i < olympiad_list.Count; i++)
								{
									Console.WriteLine($"{i + 1}. {olympiad_list[i].Name}");
								}
								Console.WriteLine("Select which entry to delete: ");
								int olympiad_select = Convert.ToInt32(Console.ReadLine()) - 1;
								var olympiad = olympiad_list[olympiad_select];
								olympiad.DeletedAt = DateTime.Now;
								_data_context.Update(olympiad);
								break;
							case 4:
								var sport_list = _data_context.Sports.Where(c => c.DeletedAt == null).ToList();
								for (int i = 0; i < sport_list.Count; i++)
								{
									Console.WriteLine($"{i + 1}. {sport_list[i].Name}");
								}
								Console.WriteLine("Select which entry to delete: ");
								int sport_select = Convert.ToInt32(Console.ReadLine()) - 1;
								var sport = sport_list[sport_select];
								sport.DeletedAt = DateTime.Now;
								_data_context.Update(sport);
								break;
							case 5:
								var athlete_list = _data_context.Athletes.Where(c => c.DeletedAt == null).ToList();
								for (int i = 0; i < athlete_list.Count; i++)
								{
									Console.WriteLine($"{i + 1}. {athlete_list[i].Name}");
								}
								Console.WriteLine("Select which entry to delete: ");
								int athlete_select = Convert.ToInt32(Console.ReadLine()) - 1;
								var athlete = athlete_list[athlete_select];
								athlete.DeletedAt = DateTime.Now;
								_data_context.Update(athlete);
								break;
							case 6:
								var result_list = _data_context.Results.Where(c => c.DeletedAt == null).ToList();
								for (int i = 0; i < result_list.Count; i++)
								{
									Console.WriteLine($"{i + 1}. {result_list[i].Medal} for {result_list[i].Athlete.Name}");
								}
								Console.WriteLine("Select which entry to delete: ");
								int result_select = Convert.ToInt32(Console.ReadLine()) - 1;
								var result = result_list[result_select];
								result.DeletedAt = DateTime.Now;
								_data_context.Update(result);
								break;
						}
						_data_context.SaveChanges();
						Console.WriteLine("Entity Entry deleted!");
						SystemPause();
					}
				}
				else if (menu_select == 5)
				{
					Console.WriteLine(@"Select which specific info to show:
1. Medal standings table by countries for a specific Olympic Games across the entire history of the Olympics.
2. Medalists from different sports from a specific Olympic Games across the entire history of the Olympics.
3. The country that won the most gold medals at a specific Olympic Games across the entire history of the Olympics.
4. The country that won the most medals at a specific Olympic Games, across the entire history, in a specific sport.
5. The athlete who has won the most gold medals in a specific sport.
6. The name of the country that hosted the Olympic Games most often.
7. The roster of Olympic athletes from a specific country.
8. Statistics of the performance of a specific country at a specific Olympic Games across the entire history of the Olympics.
");
					int selection = Convert.ToInt32(Console.ReadLine()) - 1;
					int number = 0;
					switch (selection)
					{
						case 1:
							var Medal_Table = _data_context.Results
								.Include(r => r.Olympiad)
								.ThenInclude(o => o.Country)
								.GroupBy(r => r.Olympiad.Country)
								.Select(g => new
								{
									Country = g.Key.Name,
									Gold = g.Count(r => r.Medal == MedalType.Gold),
									Silver = g.Count(r => r.Medal == MedalType.Silver),
									Bronze = g.Count(r => r.Medal == MedalType.Bronze)
								})
								.OrderByDescending(x => x.Gold)
								.ThenByDescending(x => x.Silver)
								.ThenByDescending(x => x.Bronze)
								.ToList();
                            Console.Clear();
                            foreach (var item in Medal_Table)
							{
								Console.WriteLine(item);
							}
							break;
						case 2:

							foreach (var olympiad in _data_context.Olympiads)
							{
								number++;
								Console.WriteLine("{0}. {1}", number, olympiad.Name);
							}
							int olympiad_selection = Convert.ToInt32(Console.ReadLine());
							var medalists = _data_context.Results.Include(r => r.Sport)
	.Where(r => r.OlympiadId == _data_context.Olympiads.ToList()[olympiad_selection].Id && r.Medal != MedalType.None)
	.GroupBy(r => r.Sport.Name)
	.Select(g => new
	{
		Sport = g.Key,
		Medalists = g.Select(x => x.Athlete.Name)
	})
	.ToList();
                            Console.Clear();
                            foreach (var item in medalists)
							{
								Console.WriteLine(item);
							}
							break;
						case 3:
							foreach (var olympiad in _data_context.Olympiads)
							{
								number++;
								Console.WriteLine("{0}. {1}", number, olympiad.Name);
							}
							int olympiad_select = Convert.ToInt32(Console.ReadLine());
							var bestCountry = _data_context.Results.Include(r => r.Olympiad).ThenInclude(o => o.Country)
	.Where(r => r.OlympiadId == _data_context.Olympiads.ToList()[olympiad_select].Id && r.Medal == MedalType.Gold)
	.GroupBy(r => r.Olympiad.Country.Name)
	.Select(g => new
	{
		Country = g.Key,
		GoldCount = g.Count()
	})
	.OrderByDescending(x => x.GoldCount)
	.FirstOrDefault();
                            Console.Clear();
                            Console.WriteLine(bestCountry);
							break;
						case 4:
							foreach (var sport in _data_context.Sports)
							{
								number++;
								Console.WriteLine("{0}. {1}", number, sport.Name);
							}
							int sport_select = Convert.ToInt32(Console.ReadLine());
                            Console.Clear();
                            var bestCountryInSport = _data_context.Results.Include(r => r.Olympiad).ThenInclude(o => o.Country)
    .Where(r => r.SportId == _data_context.Sports.ToList()[sport_select].Id && r.Medal != MedalType.None)
	.GroupBy(r => r.Olympiad.Country.Name)
	.Select(g => new
	{
		Country = g.Key,
		MedalCount = g.Count()
	})
	.OrderByDescending(x => x.MedalCount)
	.FirstOrDefault();
							Console.WriteLine(bestCountryInSport);
							break;
						case 5:
							foreach (var sport in _data_context.Sports)
							{
								number++;
								Console.WriteLine("{0}. {1}", number, sport.Name);
							}
							int sport_selection = Convert.ToInt32(Console.ReadLine());
                            Console.Clear();
                            var bestAthlete = _data_context.Results.Include(r => r.Athlete)
	.Where(r => r.SportId == _data_context.Sports.ToList()[sport_selection].Id && r.Medal == MedalType.Gold)
	.GroupBy(r => r.Athlete.Name)
	.Select(g => new
	{
		Athlete = g.Key,
		GoldCount = g.Count()
	})
	.OrderByDescending(x => x.GoldCount)
	.FirstOrDefault();
							Console.WriteLine(bestAthlete);
							break;
						case 6:
							var hostCountry = _data_context.Olympiads.Include(o => o.Country)
	.GroupBy(o => o.Country.Name)
	.Select(g => new
	{
		Country = g.Key,
		HostCount = g.Count()
	})
	.OrderByDescending(x => x.HostCount)
	.FirstOrDefault();
                            Console.Clear();
                            Console.WriteLine(hostCountry);
							break;
						case 7:
							foreach (var country in _data_context.Countries)
							{
								number++;
								Console.WriteLine("{0}. {1}", number, country.Name);
							}
							int country_selection = Convert.ToInt32(Console.ReadLine());
							var team = _data_context.Results.Include(r => r.Olympiad)
	.Where(r => r.Olympiad.CountryId == _data_context.Countries.ToList()[country_selection].Id)
	.GroupBy(r => r.Olympiad.Year)
	.Select(g => new
	{
		Olympiad = g.Key,
		Athletes = g.Select(x => x.Athlete.Name).Distinct()
	})
	.ToList();
                            Console.Clear();
                            foreach (var item in team)
							{
								Console.WriteLine(item.Olympiad);
								Console.WriteLine("Team of Athletes: ");
								foreach (var list_items in item.Athletes)
								{
									Console.Write($"{list_items}, ");
								}
							}
							break;
						case 8:
							foreach (var country in _data_context.Countries)
							{
								number++;
								Console.WriteLine("{0}. {1}", number, country.Name);
							}
							int country_select = Convert.ToInt32(Console.ReadLine());
							foreach (var olympiad in _data_context.Olympiads)
							{
								number++;
								Console.WriteLine("{0}. {1}", number, olympiad.Name);
							}
							int olympiad_sel = Convert.ToInt32(Console.ReadLine());
							Console.Clear();
							var stats = _data_context.Results.Include(r => r.Olympiad)
	.Where(r => r.Olympiad.CountryId == _data_context.Countries.ToList()[country_select].Id && r.OlympiadId == _data_context.Olympiads.ToList()[olympiad_sel].Id)
	.GroupBy(r => r.Medal)
	.Select(g => new
	{
		Medal = g.Key,
		Count = g.Count()
	})
	.ToList();
							foreach (var item in stats)
							{
								Console.WriteLine(item);
							}
							break;
					}
					SystemPause();
				}
				else if (menu_select == 6)
				{
					Console.WriteLine("Thank you for using the program!");
					SystemPause();
					running = false;
				}
			}
		}
	}
}
