using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UISpChapterIntrodutionWidgetData")]
	public class UISpChapterIntrodutionWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UISpChapterIntrodutionWidget";

		public UISpChapterIntrodutionWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

