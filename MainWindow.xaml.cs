using System;
using System.Windows;
using ZomatoClone.Services;
using ZomatoClone.ViewModels;

namespace ZomatoClone
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// Bridges the bootstrap phase, instantiating the in-memory data singletons,
    /// constructing the Navigation Service factory, and setting up the shell MainViewModel.
    /// </summary>
    public partial class MainWindow : Window
    {
        // Reference to our navigation service that ViewModels will use
        private NavigationService NavigationServiceSingleton { get; set; }

        public MainWindow()
        {
            InitializeComponent();

            // Step 1: Initialize our data repository service (acts as single source of truth)
            var dataService = new DummyDataService();

            // Step 2: Establish our simple, light-weight ViewModel factory delegate.
            // This instantiates page ViewModels on-demand, passing the shared singletons
            // to fulfill dependency requirements. Perfect C# logic demo for beginners!
            Func<Type, ViewModelBase> vmFactory = (type) =>
            {
                if (type == typeof(LoginViewModel))
                    return new LoginViewModel(NavigationServiceSingleton, dataService);
                
                if (type == typeof(HomeViewModel))
                    return new HomeViewModel(NavigationServiceSingleton, dataService);
                
                if (type == typeof(RestaurantDetailsViewModel))
                    return new RestaurantDetailsViewModel(NavigationServiceSingleton, dataService);
                
                if (type == typeof(CartViewModel))
                    return new CartViewModel(NavigationServiceSingleton, dataService);
                
                if (type == typeof(OrderSummaryViewModel))
                    return new OrderSummaryViewModel(NavigationServiceSingleton, dataService);

                throw new ArgumentException($"Requested ViewModel type '{type.Name}' is not registered in the factory.");
            };

            // Step 3: Instantiate the Navigation Service, providing it with the VM locator factory
            NavigationServiceSingleton = new NavigationService(vmFactory);

            // Step 4: Construct the shell MainViewModel, which watches and hosts active views
            var mainViewModel = new MainViewModel(NavigationServiceSingleton, dataService);

            // Step 5: Bind the MainWindow DataContext to the shell.
            // All child grids, headers, and controls will inherit this data binding context!
            this.DataContext = mainViewModel;
        }
    }
}