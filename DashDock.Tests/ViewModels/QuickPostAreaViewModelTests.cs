using DashDock.Models.Memos;
using DashDock.Services.Memos;
using DashDock.ViewModels;
using Moq;

namespace DashDock.Tests.ViewModels
{
    [TestFixture]
    public class QuickPostAreaViewModelTests
    {
        private Mock<IMemosApiClient> memosApiClientMock;

        [SetUp]
        public void SetUp()
        {
            memosApiClientMock = new Mock<IMemosApiClient>();
        }

        [Test]
        public void MemosTag_デフォルトでIsEnabledがTrueでプロパティ変更通知が行われること()
        {
            var tag = new MemosTag { Content = "test" };
            Assert.That(tag.IsEnabled, Is.True);

            var propertyChangedRaised = false;
            tag.PropertyChanged += (_, args) =>
            {
                if (args.PropertyName == nameof(MemosTag.IsEnabled))
                {
                    propertyChangedRaised = true;
                }
            };

            tag.IsEnabled = false;

            Assert.That(propertyChangedRaised, Is.True);
            Assert.That(tag.IsEnabled, Is.False);
        }

        [Test]
        public void InitialState_Tagsは空でInputTagは空文字であること()
        {
            var vm = new QuickPostAreaViewModel(memosApiClientMock.Object, TimeSpan.Zero);

            Assert.That(vm.Tags, Is.Not.Null);
            Assert.That(vm.Tags, Is.Empty);
            Assert.That(vm.InputTag, Is.EqualTo(string.Empty));
        }

        [Test]
        public void InputTag_プロパティ変更通知が行われること()
        {
            var vm = new QuickPostAreaViewModel(memosApiClientMock.Object, TimeSpan.Zero);
            var propertyChangedRaised = false;
            vm.PropertyChanged += (_, args) =>
            {
                if (args.PropertyName == nameof(QuickPostAreaViewModel.InputTag))
                {
                    propertyChangedRaised = true;
                }
            };

            vm.InputTag = "testTag";

            Assert.That(propertyChangedRaised, Is.True);
            Assert.That(vm.InputTag, Is.EqualTo("testTag"));
        }

        [TestCase("", false)]
        [TestCase("   ", false)]
        [TestCase("tag", true)]
        public void AddTagCommand_CanExecute_InputTagの状態に応じて実行可否が判定されること(string input, bool expectedCanExecute)
        {
            var vm = new QuickPostAreaViewModel(memosApiClientMock.Object, TimeSpan.Zero)
            {
                InputTag = input,
            };

            Assert.That(vm.AddTagCommand.CanExecute(), Is.EqualTo(expectedCanExecute));
        }

        [Test]
        public void AddTagCommand_未登録タグの場合トリムしてTagsに追加されInputTagがクリアされること()
        {
            var vm = new QuickPostAreaViewModel(memosApiClientMock.Object, TimeSpan.Zero)
            {
                InputTag = "  myTag  ",
            };

            vm.AddTagCommand.Execute();

            Assert.That(vm.Tags, Has.Some.Matches<MemosTag>(tag => tag.Content == "myTag" && tag.IsEnabled));
            Assert.That(vm.Tags.Count, Is.EqualTo(1));
            Assert.That(vm.InputTag, Is.EqualTo(string.Empty));
        }

        [Test]
        public void AddTagCommand_重複するタグの場合は追加されずInputTagがクリアされること()
        {
            var vm = new QuickPostAreaViewModel(memosApiClientMock.Object, TimeSpan.Zero)
            {
                InputTag = "tag1",
            };
            vm.AddTagCommand.Execute();

            vm.InputTag = "tag1";
            vm.AddTagCommand.Execute();

            Assert.That(vm.Tags.Count, Is.EqualTo(1));
            Assert.That(vm.InputTag, Is.EqualTo(string.Empty));
        }

        [Test]
        public void ToggleTagCommand_指定されたタグのIsEnabledがトグルされること()
        {
            var vm = new QuickPostAreaViewModel(memosApiClientMock.Object, TimeSpan.Zero);
            var tag = new MemosTag { Content = "tag1", IsEnabled = true };
            vm.Tags.Add(tag);

            vm.ToggleTagCommand.Execute(tag);
            Assert.That(tag.IsEnabled, Is.False);

            vm.ToggleTagCommand.Execute(tag);
            Assert.That(tag.IsEnabled, Is.True);
        }

        [Test]
        public void RemoveTagCommand_指定されたタグがTagsから削除されること()
        {
            var vm = new QuickPostAreaViewModel(memosApiClientMock.Object, TimeSpan.Zero)
            {
                InputTag = "tag1",
            };
            vm.AddTagCommand.Execute();

            vm.InputTag = "tag2";
            vm.AddTagCommand.Execute();

            Assert.That(vm.Tags, Has.Count.EqualTo(2));

            vm.RemoveTagCommand.Execute("tag1");

            Assert.That(vm.Tags, Has.None.Matches<MemosTag>(tag => tag.Content == "tag1"));
            Assert.That(vm.Tags, Has.Some.Matches<MemosTag>(tag => tag.Content == "tag2"));
        }

        [Test]
        public async Task PostMemoCommand_InputTagに未確定文字がある場合はタグ追加してから投稿すること()
        {
            string? postedContent = null;
            memosApiClientMock
                .Setup(c => c.CreateMemoAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .Callback<string, string, CancellationToken>((content, _, _) => postedContent = content)
                .ReturnsAsync("ok");

            var vm = new QuickPostAreaViewModel(memosApiClientMock.Object, TimeSpan.Zero)
            {
                Text = "メモの本文",
                InputTag = "uncommittedTag",
            };

            await vm.PostMemoCommand.Execute();

            Assert.That(postedContent, Does.Contain("メモの本文"));
            Assert.That(postedContent, Does.Contain("#uncommittedTag"));
            Assert.That(vm.Text, Is.EqualTo(string.Empty));
            Assert.That(vm.InputTag, Is.EqualTo(string.Empty));
            Assert.That(vm.Tags.Count, Is.EqualTo(1));
        }

        [Test]
        public async Task PostMemoCommand_TextとTagsが結合されてAPIに渡され投稿後にクリアされTagsが保持されること()
        {
            string? postedContent = null;
            memosApiClientMock
                .Setup(c => c.CreateMemoAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .Callback<string, string, CancellationToken>((content, _, _) => postedContent = content)
                .ReturnsAsync("ok");

            var vm = new QuickPostAreaViewModel(memosApiClientMock.Object, TimeSpan.Zero)
            {
                Text = "Hello",
            };

            vm.Tags.Add(new MemosTag() { Content = "dev", });
            vm.Tags.Add(new MemosTag() { Content = "#release", });

            await vm.PostMemoCommand.Execute();

            Assert.That(postedContent, Is.EqualTo("Hello\n#dev #release"));
            Assert.That(vm.Text, Is.EqualTo(string.Empty));
            Assert.That(vm.Tags, Has.Some.Matches<MemosTag>(tag => tag.Content == "dev"));
            Assert.That(vm.Tags, Has.Some.Matches<MemosTag>(tag => tag.Content == "#release"));
        }

        [Test]
        public async Task PostMemoCommand_有効なタグのみがテキストに結合されて投稿されること()
        {
            string? postedContent = null;
            memosApiClientMock
                .Setup(c => c.CreateMemoAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .Callback<string, string, CancellationToken>((content, _, _) => postedContent = content)
                .ReturnsAsync("ok");

            var vm = new QuickPostAreaViewModel(memosApiClientMock.Object, TimeSpan.Zero)
            {
                Text = "Hello",
            };

            vm.Tags.Add(new MemosTag() { Content = "dev", IsEnabled = true });
            vm.Tags.Add(new MemosTag() { Content = "ignore", IsEnabled = false });
            vm.Tags.Add(new MemosTag() { Content = "#release", IsEnabled = true });

            await vm.PostMemoCommand.Execute();

            Assert.That(postedContent, Is.EqualTo("Hello\n#dev #release"));
            Assert.That(vm.Text, Is.EqualTo(string.Empty));
            Assert.That(vm.Tags.Count, Is.EqualTo(3));
        }

        [Test]
        public async Task PostMemoCommand_すべてのタグが無効でTextも空の場合はAPI呼び出しを行わないこと()
        {
            var vm = new QuickPostAreaViewModel(memosApiClientMock.Object, TimeSpan.Zero)
            {
                Text = "   ",
            };

            vm.Tags.Add(new MemosTag() { Content = "dev", IsEnabled = false });

            await vm.PostMemoCommand.Execute();

            memosApiClientMock.Verify(
                c => c.CreateMemoAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Test]
        public async Task PostMemoCommand_TextもTagsもInputTagも空の場合はAPI呼び出しを行わないこと()
        {
            var vm = new QuickPostAreaViewModel(memosApiClientMock.Object, TimeSpan.Zero)
            {
                Text = "   ",
                InputTag = "   ",
            };

            await vm.PostMemoCommand.Execute();

            memosApiClientMock.Verify(
                c => c.CreateMemoAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()),
                Times.Never);
        }
    }
}