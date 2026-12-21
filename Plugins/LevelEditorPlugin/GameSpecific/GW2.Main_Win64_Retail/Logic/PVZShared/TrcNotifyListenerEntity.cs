using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "TrcNotifyListenerEntityData")]
	public class TrcNotifyListenerEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "TrcNotifyListener";

		public TrcNotifyListenerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

