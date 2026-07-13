using System.Collections.ObjectModel;

namespace ListViewMaui
{
    public class BookInfoRepository
    {
        private ObservableCollection<BookInfo> bookInfo;

        #region Properties

        public ObservableCollection<BookInfo> BookInfo
        {
            get { return bookInfo; }
            set { this.bookInfo = value; }
        }

        #endregion

        #region Constructor

        public BookInfoRepository()
        {
            bookInfo = new ObservableCollection<BookInfo>();
            GenerateBookInfo();
        }

        #endregion

        #region Properties

        internal void GenerateBookInfo()
        {
            bookInfo.Add(new BookInfo( "Object-Oriented Programming in C# ", "Object-oriented programming is the de facto programming paradigm" ));
			bookInfo.Add(new BookInfo( "C# Code Contracts", "Code Contracts provide a way to convey code assumptions" ));
			bookInfo.Add(new BookInfo( "Machine Learning Using C#", "You’ll learn several different approaches to applying machine learning" ));
			bookInfo.Add(new BookInfo( "Neural Networks Using C#", "Neural networks are an exciting field of software development" ));
			bookInfo.Add(new BookInfo( "Visual Studio Code", "It is a powerful tool for editing code and serves for end-to-end programming" ));
			bookInfo.Add(new BookInfo( "Android Programming", "It is provides a useful overview of the Android application lifecycle" ));
			bookInfo.Add(new BookInfo( "iOS Succinctly", "It is for developers looking to step into frightening world of iPhone" ));
			bookInfo.Add(new BookInfo( "Visual Studio 2015", "The new version of the widely-used integrated development environment" ));
			bookInfo.Add(new BookInfo( "Xamarin.Forms", "Its creates mappings from its C# classes and controls directly" ));
			bookInfo.Add(new BookInfo( "Windows Store Apps", "Windows Store apps present a radical shift in Windows development" ));
			bookInfo.Add(new BookInfo( "Agile Software Development",  "Learning new development processes can be difficult" ));
			bookInfo.Add(new BookInfo( "Assembly Language", "Assembly language is as close to writing machine code" ));
			bookInfo.Add(new BookInfo( "Cryptography in .NET", "Cryptography is used throughout software to protect all kinds of information" ));
			bookInfo.Add(new BookInfo( "Entity Framework Code First", "Follow author Ricardo Peres as he introduces the newest development mode" ));
			bookInfo.Add(new BookInfo( "Localization for .NET", "Learn to write applications that support different languages and cultures" ));
        }

        #endregion
    }
}
