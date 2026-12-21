using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "RandomDelayEntityData")]
	public class RandomDelayEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "RandomDelay";
		public override dynamic Realm => Data.Realm;
		public override IEnumerable<ConnectionDesc> Events
		{
			get => new List<ConnectionDesc>()
			{
				new ConnectionDesc("In", Direction.In),
				new ConnectionDesc("Out", Direction.Out)
			};
		}

		public RandomDelayEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

