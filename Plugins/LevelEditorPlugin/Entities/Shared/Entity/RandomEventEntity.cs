using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "RandomEventEntityData")]
	public class RandomEventEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "RandomEvent";
		public override dynamic Realm => Data.Realm;
		public override IEnumerable<ConnectionDesc> Events
		{
			get => new List<ConnectionDesc>()
			{
				new ConnectionDesc("In", Direction.In),
				new ConnectionDesc("OnSuccess", Direction.Out)
			};
		}

		public RandomEventEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

